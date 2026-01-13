'use client';

import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { apiClient } from '../../lib/api-client';
import WeatherCard from '../../components/weather-card';
import { WeatherData } from '../../types';

export default function Weather() {
  const [lat, setLat] = useState('');
  const [lon, setLon] = useState('');
  const [currentCoords, setCurrentCoords] = useState<{ lat: number; lon: number } | null>(null);

  const fetchWeather = async (lat: number, lon: number): Promise<WeatherData> => {
    return apiClient.get(`/weather/forecast?lat=${lat}&lon=${lon}`);
  };

  const { data, error, isLoading } = useQuery({
    queryKey: ['weather', currentCoords?.lat, currentCoords?.lon],
    queryFn: () => currentCoords ? fetchWeather(currentCoords.lat, currentCoords.lon) : Promise.reject('No coords'),
    enabled: !!currentCoords,
  });

  const getCurrentLocation = () => {
    if (navigator.geolocation) {
      navigator.geolocation.getCurrentPosition(
        (position) => {
          setCurrentCoords({
            lat: position.coords.latitude,
            lon: position.coords.longitude,
          });
        },
        (error) => {
          alert('Error getting location: ' + error.message);
        }
      );
    } else {
      alert('Geolocation not supported');
    }
  };

  const handleSearch = () => {
    const latNum = parseFloat(lat);
    const lonNum = parseFloat(lon);
    if (isNaN(latNum) || isNaN(lonNum) || latNum < -90 || latNum > 90 || lonNum < -180 || lonNum > 180) {
      alert('Invalid coordinates');
      return;
    }
    setCurrentCoords({ lat: latNum, lon: lonNum });
  };

  return (
    <div className="container mx-auto p-8">
      <h1 className="text-2xl font-bold mb-4">Weather Dashboard</h1>

      <div className="mb-6">
        <button
          onClick={getCurrentLocation}
          className="bg-blue-500 text-white px-4 py-2 rounded mr-4"
        >
          Get Current Location Weather
        </button>
      </div>

      <div className="mb-6">
        <input
          type="text"
          placeholder="Latitude (-90 to 90)"
          value={lat}
          onChange={(e) => setLat(e.target.value)}
          className="border p-2 mr-2"
        />
        <input
          type="text"
          placeholder="Longitude (-180 to 180)"
          value={lon}
          onChange={(e) => setLon(e.target.value)}
          className="border p-2 mr-2"
        />
        <button
          onClick={handleSearch}
          className="bg-green-500 text-white px-4 py-2 rounded"
        >
          Search by Coordinates
        </button>
      </div>

      {isLoading && <p>Loading...</p>}
      {error && <p className="text-red-500">Error: {(error as Error).message}</p>}
      {data && <WeatherCard data={data} />}
    </div>
  );
}