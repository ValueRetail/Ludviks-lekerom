'use server';

import { generateResponse } from '@/lib/ai-stream';

function generateFallbackResponse(intent: string, data: string): string {
  if (intent === 'weather') {
    return `Based on the latest weather information: ${data}`;
  }
  if (intent === 'starwars') {
    return `Here's information about this Star Wars character: ${data}`;
  }
  if (intent === 'company') {
    return `Here's the company information available: ${data}`;
  }
  return `Here's the requested information: ${data}`;
}

export async function generateChatResponse(messages: any[]) {
  try {
    console.log('Server action called with messages:', messages.length);
      const result = await generateResponse(messages);

      // Check if AI returned JSON or tool-like response instead of natural text
      const trimmedText = result?.text?.trim() || '';
      const jsonPatterns = [
        /^\s*\[/,  // Arrays like [ { "type": "text", ... } ]
        /^\s*\{/,  // Objects
        /"type":\s*"text"/,  // Tool response format
        /"text":\s*"/,  // Content field
        /Weather in/,  // Raw weather format
        /Found \d+ Star Wars/  // Raw Star Wars format
      ];

      const isJsonOrToolResponse = jsonPatterns.some(pattern => pattern.test(trimmedText)) ||
                                   trimmedText.includes('"type":') ||
                                   trimmedText.includes('"text":');

      if (isJsonOrToolResponse && result?.isRealTime) {
        console.warn('AI returned JSON/tool response for real-time query, using fallback');
        if (result) {
          result.text = generateFallbackResponse(result.intent || 'unknown', result.realTimeData || '');
        }
      }

      return {
        text: result.text || '',
        toolCalls: result.toolCalls || [],
        toolResults: result.toolResults || [],
        isRealTime: result.isRealTime || false,
        dataSource: result.dataSource || undefined,
        error: result.error || false,
        success: true
      };
  } catch (error: any) {
    console.error('Server action error:', error);
    return {
      text: '',
      toolCalls: [],
      toolResults: [],
      isRealTime: false,
      dataSource: undefined,
      error: error.message,
      success: false
    };
  }
}