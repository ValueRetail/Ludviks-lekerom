import ReactMarkdown from 'react-markdown';
import { WeatherWidget } from './WeatherWidget';
import { CompanyList } from './CompanyList';
import { LegalResults } from './LegalResults';

interface Message {
  id: string;
  role: 'user' | 'assistant';
  content: string;
  toolCalls?: any[];
  toolResults?: any[];
  isRealTime?: boolean;
  dataSource?: string;
  error?: boolean;
}

interface MessageBubbleProps {
  message: Message;
}

export function MessageBubble({ message }: MessageBubbleProps) {
  const isUser = message.role === 'user';

  return (
    <div className={`flex ${isUser ? 'justify-end' : 'justify-start'}`}>
      <div
        className={`max-w-[80%] rounded-lg px-4 py-2 ${
          isUser
            ? 'bg-blue-500 text-white'
            : message.error
            ? 'bg-red-50 border border-red-200 text-gray-900'
            : message.isRealTime
            ? 'bg-green-50 border border-green-200 text-gray-900'
            : 'bg-white border border-gray-200 text-gray-900'
        }`}
      >
        {message.isRealTime && !isUser && (
          <div className="real-time-badge mb-2">
            🔴 LIVE DATA • {message.dataSource}
          </div>
        )}
        {message.error && !isUser && (
          <div className="error-badge mb-2">
            ❌ CONNECTION FAILED
          </div>
        )}
        <div className="prose prose-sm max-w-none">
          <ReactMarkdown>{message.content}</ReactMarkdown>
        </div>

        {message.toolResults && message.toolResults.length > 0 && (
          <div className="mt-4 space-y-2">
            {message.toolResults.map((result, index) => (
              <ToolResultRenderer key={index} result={result} />
            ))}
          </div>
        )}
      </div>
    </div>
  );
}

function ToolResultRenderer({ result }: { result: any }) {
  if (typeof result === 'string') {
    // Try to detect what kind of result it is
    if (result.includes('Current weather') || result.includes('Forecast:')) {
      return <WeatherWidget data={parseWeatherData(result)} />;
    }
    if (result.includes('Companies found for')) {
      return <CompanyList data={parseCompanyData(result)} />;
    }
    if (result.includes('Legal documents found') || result.includes('No legal documents found')) {
      return <LegalResults data={parseLegalData(result)} />;
    }
    return <div className="text-sm text-gray-600 bg-gray-50 p-2 rounded">{result}</div>;
  }

  return <div className="text-sm text-gray-600 bg-gray-50 p-2 rounded">
    {JSON.stringify(result, null, 2)}
  </div>;
}

function parseWeatherData(text: string) {
  // Simple parsing - in real app, might need better parsing
  return { raw: text };
}

function parseCompanyData(text: string) {
  // Simple parsing
  return { raw: text };
}

function parseLegalData(text: string) {
  // Simple parsing
  return { raw: text };
}