'use client';

import { useState, useEffect } from 'react';
import { useQuery } from '@tanstack/react-query';
import { apiClient } from '../../lib/api-client';
import CompanyList from '../../components/company-list';
import { CompanySearchResult } from '../../types';

export default function Companies() {
  const [query, setQuery] = useState('');
  const [searchTerm, setSearchTerm] = useState('');
  const [isLoggedIn, setIsLoggedIn] = useState(false);

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect
    setIsLoggedIn(document.cookie.includes('token='));
  }, []);

  const fetchCompanies = async (q: string): Promise<CompanySearchResult> => {
    if (!q) return { companies: [], total: 0, page: 1, pageSize: 10 };

    // Check if query is an organization number (9 digits)
    const isOrgNumber = /^\d{9}$/.test(q.trim());

    if (isOrgNumber) {
      // For org number searches, use the search endpoint (API handles org numbers internally)
      return apiClient.get(`/company/search?name=${encodeURIComponent(q.trim())}&page=1&size=10`);
    } else {
      // For company name searches
      return apiClient.get(`/company/search?name=${encodeURIComponent(q)}&page=1&size=10`);
    }
  };

  const { data, error, isLoading } = useQuery({
    queryKey: ['companies', searchTerm],
    queryFn: () => fetchCompanies(searchTerm),
    enabled: searchTerm.length > 0 && isLoggedIn,
  });

  const handleSearch = () => {
    setSearchTerm(query);
  };

  return (
    <div className="container mx-auto p-8">
      <h1 className="text-2xl font-bold mb-4">Company Registry Search</h1>

      <div className="mb-6">
        <input
          type="text"
          placeholder="Search by name or organization number"
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          className="border p-2 mr-2 w-80"
          onKeyPress={(e) => e.key === 'Enter' && handleSearch()}
        />
        <button
          onClick={handleSearch}
          className="bg-blue-500 text-white px-4 py-2 rounded"
        >
          Search
        </button>
      </div>

      {isLoading && <p>Loading...</p>}
      {error && <p className="text-red-500">Error: {(error as Error).message}</p>}
      {searchTerm && !isLoggedIn && <p className="text-yellow-500">Please login to search companies.</p>}
      {data && data.companies && <CompanyList companies={data.companies} />}
    </div>
  );
}