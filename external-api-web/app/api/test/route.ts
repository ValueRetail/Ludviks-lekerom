import { generateChatResponse } from '../../chat/actions';
import { NextResponse } from 'next/server';

export async function GET() {
  try {
    console.log('Testing server action directly');

    const messages = [
      { role: 'system', content: 'You are a helpful assistant with access to Norwegian weather, company, and legal data. Always use the available tools to provide accurate information.' },
      { role: 'user', content: 'What is the weather like in Trondheim? Please use the get_forecast tool to get accurate information.' }
    ];

    const result = await generateChatResponse(messages);

    return NextResponse.json({
      success: result.success,
      response: result.text,
      toolCallsCount: result.toolCalls?.length || 0,
      toolResultsCount: result.toolResults?.length || 0,
      hasWeatherTool: result.toolCalls?.some((tc: any) => tc.name === 'get_forecast') || false,
      hasToolResults: (result.toolResults?.length || 0) > 0,
      toolResults: result.toolResults,
      error: result.error
    });
  } catch (error: any) {
    console.error('Error in test API:', error);
    return NextResponse.json({
      success: false,
      error: error.message
    }, { status: 500 });
  }
}