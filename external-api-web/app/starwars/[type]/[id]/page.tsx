'use client';

import { useQuery } from '@tanstack/react-query';
import { use } from 'react';
import Link from 'next/link';
import { apiClient } from '../../../../lib/api-client';
import { StarWarsEntity } from '../../../../types';

interface PageProps {
  params: Promise<{ type: string; id: string }>;
}

export default function StarWarsDetails({ params }: PageProps) {
  const resolvedParams = use(params);
  const { type, id } = resolvedParams;
  const { data, error, isLoading } = useQuery({
    queryKey: ['starwars', type, id],
    queryFn: () => apiClient.get(`/starwars/entity/${type}/${id}`) as Promise<StarWarsEntity>,
  });

  if (isLoading) return <p>Loading...</p>;
  if (error) return <p className="text-red-500">Error: {(error as Error).message}</p>;

  return (
    <div className="container mx-auto p-8">
      <Link href="/starwars" className="inline-block mb-4 px-4 py-2 bg-blue-500 text-white rounded hover:bg-blue-600">
        ← Back to Search
      </Link>
      <h1 className="text-2xl font-bold mb-4">{data?.name || data?.title}</h1>
      {data && (
        <div className="bg-gray-50 p-6 rounded-lg shadow-sm space-y-4">
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <div>
              <strong>ID:</strong> {data.id}
            </div>
            <div>
              <strong>Type:</strong> {data.type}
            </div>
            <div className="md:col-span-2">
              <strong>URL:</strong> <a href={data.url} target="_blank" rel="noopener noreferrer" className="text-blue-500 hover:underline">{data.url}</a>
            </div>
          </div>
          {data.details && (
            <div>
              <strong>Details:</strong>
              <ul className="list-disc list-inside mt-2 space-y-1">
                {data.details.split(', ').map((detail, index) => (
                  <li key={index}>{detail.trim()}</li>
                ))}
              </ul>
            </div>
          )}
        </div>
      )}
    </div>
  );
}