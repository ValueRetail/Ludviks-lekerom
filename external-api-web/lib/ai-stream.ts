import { getMcpClient, ToolDefinition } from './mcp-client';
import { detectToolIntent, extractToolArgs } from './intent-detection';

export async function generateResponse(messages: any[]) {
  if (!process.env.OPENAI_API_KEY) {
    throw new Error('OPENAI_API_KEY environment variable is not set');
  }

  const lastMessage = messages[messages.length - 1];
  const intent = detectToolIntent(lastMessage.content);
  let realTimeData: string | null = null;
  let realTimeIntent: string | null = null;

  // Attempt to fetch real-time data if intent detected
  if (intent) {
    console.log(`Detected ${intent} intent, attempting to get real-time data`);

    try {
      const mcpClient = getMcpClient();
      await mcpClient.connect();

        const args = extractToolArgs(intent, lastMessage.content);
        // CompanyTool expects { query: "...", action: "..." } format

        const toolName = intent === 'weather' ? 'get_forecast' :
                        intent === 'company' ? (args.action === 'info' ? 'get_company_info' : 'search_companies') :
                        'search_star_wars';
       console.log(`Calling ${toolName} with args:`, args);

      const result = await mcpClient.executeTool(toolName, args);
      realTimeData = extractRealData(intent, result);
      realTimeIntent = intent;

      console.log(`Real-time data obtained: ${realTimeData?.substring(0, 100) || 'none'}...`);

    } catch (error) {
      console.error('Real-time data fetch failed:', error);
      // Continue with normal AI flow
    }
  }

  // Always initialize AI response generation
  const mcpClient = getMcpClient();
  let tools: any[] = [];
  try {
    console.log('Connecting to MCP server...');
    await mcpClient.connect();
    const toolDefinitions = mcpClient.getTools();
    console.log('Tool definitions:', toolDefinitions.length, 'tools');
    tools = toolDefinitions.map((t: ToolDefinition) => ({
      type: 'function',
      function: {
        name: t.name,
        description: t.description,
        parameters: t.inputSchema,
      },
    }));
    console.log('MCP tools loaded:', tools.length, 'tools:', tools.map(t => t.function.name));
  } catch (error) {
    console.error('Failed to connect to MCP server:', error);
    // Continue without tools if MCP fails
  }

  const systemContent = realTimeData
    ? `You are a helpful AI assistant.

CRITICAL INSTRUCTIONS:
- Use this verified current information to answer the user's question: ${realTimeData}
- Respond in natural, conversational English only
- NEVER return JSON, code, structured data, or tool responses
- Act like a knowledgeable human assistant sharing current facts
- Do not mention "real-time data", APIs, sources, or internal processes`
    : `You are a helpful assistant with access to global weather data, Norwegian company information, and Star Wars data.

Available tools: ${tools.map(t => t.function.name).join(', ')}

When users ask about weather anywhere in the world, use the get_forecast tool. It works for any location on earth - you can provide either:
- A city/location name (e.g., "Tokyo", "New York", "Mount Everest")
- Latitude and longitude coordinates for precise locations

For company information:
- Use search_companies when the user wants to search for companies by name
- Use get_company_info when the user provides a specific organization number or wants detailed info about a known company
Both tools work with Norwegian business registry data.
For Star Wars information, use search_star_wars for character data.

Always use the available tools to provide accurate, real information.`;

  const systemMessage = {
    role: 'system',
    content: systemContent
  };
  const apiMessages = [systemMessage, ...messages.map(m => ({ role: m.role, content: m.content }))];

  // Call xAI API
  let toolCalls: any[] = [];
  let toolResults: any[] = [];

  console.log('Calling xAI API with messages:', apiMessages.length, 'messages, realTimeData:', !!realTimeData);
  const response = await fetch('https://api.x.ai/v1/chat/completions', {
    method: 'POST',
    headers: {
      'Authorization': `Bearer ${process.env.OPENAI_API_KEY}`,
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({
       model: 'grok-code-fast-1',
      messages: apiMessages,
      tools: tools.length > 0 && !realTimeData ? tools : undefined,
      max_tokens: 1000,
    }),
  });
  console.log('xAI API response status:', response.status, response.statusText);

   if (!response.ok) {
     return {
       text: '',
       toolCalls: [],
       toolResults: [],
       isRealTime: false,
       dataSource: undefined,
       intent: undefined,
       realTimeData: undefined,
       error: `API request failed: ${response.status}`
     };
   }

  const data = await response.json();
  console.log('xAI API response data:', JSON.stringify(data, null, 2));
  const assistantMessage = data.choices?.[0]?.message?.content || '';
  console.log('Assistant message:', assistantMessage?.substring(0, 100), '...');

   // Collect tool calls if any (only for non-real-time queries)
   toolCalls = data.choices?.[0]?.message?.tool_calls || [];

   // Handle tool calls (for non-real-time queries)
   toolResults = [];
   if (toolCalls.length > 0 && !realTimeData) {
     for (const toolCall of toolCalls) {
       if (toolCall.function) {
         try {
           const args = JSON.parse(toolCall.function.arguments || '{}');
           console.log('Executing tool:', toolCall.function.name, 'with args:', args);
           const result = await mcpClient.executeTool(toolCall.function.name, args);
           toolResults.push(result);
           console.log('Tool result:', result);
         } catch (error) {
           console.error('Tool execution error:', error);
           toolResults.push({ error: error instanceof Error ? error.message : String(error) });
         }
       }
     }
   }

   return {
     text: assistantMessage,
     toolCalls,
     toolResults,
     isRealTime: !!realTimeIntent,
     dataSource: realTimeIntent ? getDataSource(realTimeIntent) : undefined,
     intent: realTimeIntent,
     realTimeData: realTimeData,
     error: false
   };
}

function getDataSource(intent: string): string {
  const sources = {
    weather: 'MET Norway API',
    company: 'Brønnøysundregistrene (Brreg)',
    starwars: 'SWAPI'
  };
  return sources[intent as keyof typeof sources] || 'Unknown';
}

function extractRealData(intent: string, toolResult: any): string {
  try {
    if (Array.isArray(toolResult) && toolResult[0]?.text) {
      const text = toolResult[0].text;

      if (intent === 'weather') {
        // Handle JSON error responses (both single and double quotes)
        if (text.includes('"error"') || text.includes("'error'") || text.includes('Weather API error')) {
          return "I'm having trouble getting weather information right now. Please try again later.";
        }

        // Handle location not found
        if (text.includes('location not found') || text.includes('No weather data')) {
          return "I couldn't find weather information for that location. Please try a different city or check the spelling.";
        }

        // Parse successful weather data into natural format
        const match = text.match(/Weather in ([^:]+): ([^,]+), ([^,]+), Wind: ([^,]+), Humidity: (.+)%/);
        if (match) {
          const [, location, temp, condition, wind, humidity] = match;
          return `The current weather in ${location} is ${temp} with ${condition.toLowerCase()} conditions, ${wind} wind speed, and ${humidity}% humidity.`;
        }

        return `Current weather information: ${text}`;
      }

      if (intent === 'starwars') {
        // Handle JSON error responses first (both single and double quotes)
        if ((text.includes('"type": "text"') || text.includes("'type': 'text'")) &&
            (text.includes('"text": "No Star Wars') || text.includes("'text': 'No Star Wars'") ||
             text.includes('"text": "Character not found"') || text.includes("'text': 'Character not found'"))) {
          return "I couldn't find any Star Wars information matching that search. Try searching for a specific character like 'Luke Skywalker' or movie like 'The Empire Strikes Back'.";
        }

        // Handle API errors
        if (text.includes('Star Wars search API error') || text.includes('Star Wars entities search API error')) {
          return "I'm having trouble accessing Star Wars information right now. Please try again later.";
        }

        // Check if this is a movie response
        if (text.includes('Episode ID:')) {
          // Parse movie data into natural format
          const lines = text.split('\n');
          const titleLine = lines.find((l: string) => l.includes('Title:'));
          const episodeLine = lines.find((l: string) => l.includes('Episode ID:'));
          const directorLine = lines.find((l: string) => l.includes('Director:'));
          const releaseLine = lines.find((l: string) => l.includes('Release Date:'));

          const title = titleLine ? titleLine.replace('Title:', '').trim() : '';
          const episode = episodeLine ? episodeLine.replace('Episode ID:', '').trim() : '';
          const director = directorLine ? directorLine.replace('Director:', '').trim() : '';
          const release = releaseLine ? releaseLine.replace('Release Date:', '').trim().split('-')[0] : '';

          // Episode-specific conversational responses
          const episodeNames: { [key: string]: string } = {
            '4': 'A New Hope',
            '5': 'The Empire Strikes Back',
            '6': 'Return of the Jedi',
            '1': 'The Phantom Menace',
            '2': 'Attack of the Clones',
            '3': 'Revenge of the Sith',
            '7': 'The Force Awakens',
            '8': 'The Last Jedi',
            '9': 'The Rise of Skywalker'
          };

          const fullTitle = episodeNames[episode] || title;

          if (episode === '4') {
            return `"${fullTitle}" is Episode ${episode} of the Star Wars saga, directed by ${director} and released in ${release}. It introduces Luke Skywalker and the Rebel Alliance's fight against the Empire.`;
          } else if (episode === '5') {
            return `"${fullTitle}" is Episode ${episode}, directed by ${director} and released in ${release}. It continues Luke's Jedi training and features the iconic battle on Hoth.`;
          } else if (episode === '6') {
            return `"${fullTitle}" is Episode ${episode}, directed by ${director} and released in ${release}. It concludes the original trilogy with the final battle against the Empire.`;
          } else {
            return `"${fullTitle}" is Episode ${episode} of the Star Wars saga, directed by ${director} and released in ${release}.`;
          }
        }

        // Check if this is a movie list response
        if (text.includes('movies') && text.includes('Found')) {
          const filmMatches = text.match(/Found (\d+) Star Wars movies?:\s*\n\n([\s\S]*)/);
          if (filmMatches) {
            const count = filmMatches[1];
            const filmList = filmMatches[2];

            // Extract just the titles from the detailed response
            const titleMatches = filmList.match(/([^\n]+)\n/g);
            const titles: string[] = [];
            if (titleMatches) {
              for (const match of titleMatches) {
                const title = match.trim();
                if (title && !title.includes('ID:') && !title.includes('Type:') && !title.includes('URL:') && !title.includes('Details:')) {
                  titles.push(title);
                }
              }
            }

            if (titles.length === 0) {
              return "I couldn't find any Star Wars movies matching your search.";
            } else if (titles.length === 1) {
              return `I found one Star Wars movie: "${titles[0]}".`;
            } else {
              return `I found ${titles.length} Star Wars movies: ${titles.map(t => `"${t}"`).join(', ')}.`;
            }
          }
        }

        // Handle character movie cross-reference queries
        if (text.includes('appears in:')) {
          const match = text.match(/(.+?)\s+appears in:\s*(.+)/);
          if (match) {
            const character = match[1];
            const movies = match[2];
            return `${character} appears in these Star Wars movies: ${movies}.`;
          }
        }

        // Parse character data into natural format (existing logic)
        const lines = text.split('\n');
        const nameLine = lines.find((l: string) => l.trim() && !l.includes('Found') && !l.includes('ID:') && !l.includes('Type:') && !l.includes('URL:') && !l.includes('Details:'));
        const heightLine = lines.find((l: string) => l.includes('Height:'));
        const massLine = lines.find((l: string) => l.includes('Mass:'));
        const hairColorLine = lines.find((l: string) => l.includes('Hair Color:'));
        const skinColorLine = lines.find((l: string) => l.includes('Skin Color:'));
        const eyeColorLine = lines.find((l: string) => l.includes('Eye Color:'));
        const birthYearLine = lines.find((l: string) => l.includes('Birth Year:'));
        const genderLine = lines.find((l: string) => l.includes('Gender:'));
        const homeworldLine = lines.find((l: string) => l.includes('Homeworld:'));

        let characterInfo = '';
        if (nameLine) characterInfo += `${nameLine.trim()}`;
        if (genderLine) characterInfo += `, ${genderLine.replace('Gender:', '').toLowerCase().trim()}`;
        if (heightLine) characterInfo += `, ${heightLine.replace('Height:', '').trim()} tall`;
        if (massLine) characterInfo += `, ${massLine.replace('Mass:', '').trim()}kg`;
        if (hairColorLine) characterInfo += `, ${hairColorLine.replace('Hair Color:', '').trim()} hair`;
        if (skinColorLine) characterInfo += `, ${skinColorLine.replace('Skin Color:', '').trim()} skin`;
        if (eyeColorLine) characterInfo += `, ${eyeColorLine.replace('Eye Color:', '').trim()} eyes`;
        if (birthYearLine) characterInfo += `, born ${birthYearLine.replace('Birth Year:', '').trim()}`;
        if (homeworldLine) characterInfo += `, from ${homeworldLine.replace('Homeworld:', '').trim()}`;

        return characterInfo || `Star Wars information: ${text}`;
      }

      if (intent === 'company') {
        // Temporary debug logging for testing
        console.log('Company response analysis:');
        console.log('- Text contains type:', text.includes('type'));
        console.log('- Text contains Company not found:', text.includes('Company not found'));
        console.log('- JSON parseable:', (() => { try { JSON.parse(text); return true; } catch { return false; } })());

        // Layer 1: Enhanced pattern matching for JSON responses (both quote types)
        if ((text.includes('"type": "text"') || text.includes("'type': 'text'")) &&
            (text.includes('"text": "Company not found"') || text.includes("'text': 'Company not found'"))) {
          console.log('Layer 1: Pattern matching detected JSON company error');
          return "I couldn't find any company information matching your search. Please check the organization number or try searching with a company name.";
        }

        // Layer 2: JSON parsing fallback for edge cases
        try {
          const parsed = JSON.parse(text);
          if (Array.isArray(parsed) && parsed.length > 0 &&
              parsed[0].type === 'text' && parsed[0].text === 'Company not found') {
            console.log('Layer 2: JSON parsing fallback detected company error');
            return "I couldn't find any company information matching your search. Please check the organization number or try searching with a company name.";
          }
        } catch (e) {
          // Not valid JSON, continue with other checks
        }

        // Layer 3: Additional API error patterns
        if (text.includes('Company info API error') || text.includes('BRREG API error')) {
          console.log('Layer 3: API error pattern detected');
          return "I'm having trouble accessing company information right now. Please try again in a moment.";
        }

        // Handle plain text error responses (fallback)
        if (text.includes('Company not found')) {
          console.log('Fallback: Plain text error detected');
          return "I couldn't find any company information matching your search. Please check the organization number or try searching with a company name.";
        }

        // Handle plain text error responses
        if (text.includes('Company not found')) {
          return "I couldn't find any company information matching your search. Please check the organization number or try searching with a company name.";
        }

        // Handle API errors
        if (text.includes('Company info API error')) {
          return "I'm having trouble accessing company information right now. Please try again in a moment.";
        }

        // Parse successful single company responses
        if (text.startsWith('Company:')) {
          const companyMatch = text.match(/Company:\s*([^,]+),\s*Org#:\s*([^,]+),\s*Address:\s*([^,]+),\s*Industry:\s*(.+)/);
          if (companyMatch) {
            const [, name, orgNumber, address, industry] = companyMatch;
            return `${name} is a company registered in Norway with organization number ${orgNumber}. It's located at ${address} and operates in the ${industry.toLowerCase()} sector.`;
          }
        }

        // Parse company search results
        if (text.startsWith('Found') && text.includes('companies')) {
          const foundMatch = text.match(/Found (\d+) companies?:\s*(.+)/);
          if (foundMatch) {
            const [, count, companies] = foundMatch;
            const companyList = companies.split(', ');
            if (parseInt(count) === 1) {
              return `I found one company matching your search: ${companyList[0]}.`;
            } else {
              return `I found ${count} companies matching your search: ${companyList.slice(0, 5).join(', ')}${parseInt(count) > 5 ? '...' : ''}.`;
            }
          }
        }

        // Fallback for unrecognized responses
        return `Here's the company information I found: ${text}`;
      }

        if (text.startsWith('Company:')) {
          // Parse single company info: "Company: {Name}, Org#: {OrgNumber}, Address: {Address}, Industry: {Industry}"
          const companyMatch = text.match(/Company:\s*([^,]+),\s*Org#:\s*([^,]+),\s*Address:\s*([^,]+),\s*Industry:\s*(.+)/);
          if (companyMatch) {
            const [, name, orgNumber, address, industry] = companyMatch;
            return `${name} is a company registered in Norway with organization number ${orgNumber}. It's located at ${address} and operates in the ${industry.toLowerCase()} sector.`;
          }
        }

        if (text.startsWith('Found')) {
          // Parse company search results: "Found X companies: Company1, Company2, ..."
          const foundMatch = text.match(/Found (\d+) companies?:\s*(.+)/);
          if (foundMatch) {
            const [, count, companies] = foundMatch;
            const companyList = companies.split(', ').slice(0, 5); // Limit to first 5
            if (parseInt(count) === 1) {
              return `I found one company matching your search: ${companyList[0]}.`;
            } else if (parseInt(count) <= 5) {
              return `I found ${count} companies matching your search: ${companyList.join(', ')}.`;
            } else {
              return `I found ${count} companies matching your search. Here are the first few: ${companyList.join(', ')}.`;
            }
          }
        }

        return `Here's the company information I found: ${text}`;
      }

    return 'Real-time information retrieved successfully.';
  } catch (error) {
    console.error('Error extracting real data:', error);
    return 'Current information available.';
  }
}