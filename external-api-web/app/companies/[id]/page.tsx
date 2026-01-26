'use client';

import { use } from 'react';
import { useQuery } from '@tanstack/react-query';
import { apiClient } from '../../../lib/api-client';
import { Company } from '../../../types';

interface PageProps {
  params: Promise<{ id: string }>;
}

export default function CompanyDetails({ params }: PageProps) {
  const resolvedParams = use(params);
  const { data, error, isLoading } = useQuery({
    queryKey: ['company', resolvedParams.id],
    queryFn: () => apiClient.get(`/company/details/${resolvedParams.id}`) as Promise<Company>,
  });

  if (isLoading) return <p>Loading...</p>;
  if (error) return <p className="text-red-500">Error: {(error as Error).message}</p>;

  return (
    <div className="container mx-auto p-8">
      <h1 className="text-2xl font-bold mb-4">Company Details</h1>
      {data && (
        <div className="border rounded-lg p-6 shadow-md max-w-2xl">
          <h2 className="font-bold text-xl mb-2">{data.name}</h2>
          <p className="mb-1"><strong>Organization Number:</strong> {data.organizationNumber}</p>
          {data.address && <p className="mb-1"><strong>Address:</strong> {data.address}</p>}
        </div>
      )}
    </div>
  );
}