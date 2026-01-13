import { WeatherData } from '../types';

interface WeatherCardProps {
  data: WeatherData;
}

export default function WeatherCard({ data }: WeatherCardProps) {
  console.log('Weather data:', data);
  return (
    <div className="bg-white border rounded-lg p-6 shadow-md max-w-md mx-auto">
      <div className="text-center mb-4">
        <h2 className="text-xl font-bold">Current Weather</h2>
        <p className="text-3xl font-semibold">{data.temperature != null ? `${data.temperature}°C` : data.forecast?.[0]?.temperature != null ? `${data.forecast[0].temperature}°C` : 'Temperature unavailable'}</p>
        <p className="text-lg">{data.symbol}</p>
      </div>
      <div>
        <h3 className="font-semibold mb-2">Next 24 Hours</h3>
        <div className="grid grid-cols-4 gap-2">
          {data.forecast?.slice(0, 4).map((item, index) => (
            <div key={index} className="text-center p-2 bg-gray-100 rounded">
              <p className="text-sm">{item.time}</p>
              <p className="font-medium">{item.temperature != null ? `${item.temperature}°C` : 'N/A'}</p>
              <p className="text-xs">{item.symbol}</p>
            </div>
          ))}
        </div>
      </div>
    </div>
  );
}