interface WeatherWidgetProps {
  data: {
    raw: string;
  };
}

export function WeatherWidget({ data }: WeatherWidgetProps) {
  // Simple parsing - in a real app, you'd parse the text properly
  const lines = data.raw.split('\n');
  const current = lines.find(l => l.includes('Current weather'));
  const forecast = lines.filter(l => l.includes('°C'));

  return (
    <div className="bg-blue-50 border border-blue-200 rounded-lg p-4">
      <h3 className="font-semibold text-blue-900 mb-2">Weather Information</h3>
      {current && (
        <div className="text-sm text-blue-800 mb-2">{current}</div>
      )}
      {forecast.length > 0 && (
        <div className="space-y-1">
          <h4 className="text-sm font-medium text-blue-900">Forecast:</h4>
          {forecast.map((item, index) => (
            <div key={index} className="text-sm text-blue-700">{item}</div>
          ))}
        </div>
      )}
    </div>
  );
}