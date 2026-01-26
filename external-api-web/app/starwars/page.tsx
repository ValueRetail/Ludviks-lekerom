'use client';

import { useState, useEffect } from 'react';
import { useQuery } from '@tanstack/react-query';
import Link from 'next/link';
import { apiClient } from '../../lib/api-client';
import { StarWarsSearchResult, StarWarsEntity } from '../../types';

export default function StarWars() {
  const [query, setQuery] = useState('');
  const [searchTerm, setSearchTerm] = useState('');
  const [entityType, setEntityType] = useState<'people' | 'films'>('people');
  const [favorites, setFavorites] = useState<{id: string, type: string, name: string}[]>([]);
  const [validationError, setValidationError] = useState('');

  useEffect(() => {
    /* eslint-disable react-hooks/set-state-in-effect */
    const stored = localStorage.getItem('starWarsFavorites');
    if (stored) {
      const parsed = JSON.parse(stored);
      // Migrate old format if needed
      const migrated = parsed.map((fav: any) => ({
        id: fav.id,
        type: fav.type,
        name: fav.name || `${fav.type === 'people' ? 'Character' : 'Film'} ${fav.id}`
      }));
      setFavorites(migrated);
    }
    /* eslint-enable react-hooks/set-state-in-effect */
  }, []);

  const fetchStarWars = async (q: string, type: string): Promise<StarWarsSearchResult> => {
    if (!q) return { totalCount: 0, entities: [] };
    return apiClient.get(`/starwars/search?query=${encodeURIComponent(q)}&entityType=${type}`);
  };

  const { data, error, isLoading } = useQuery({
    queryKey: ['starwars', searchTerm, entityType],
    queryFn: () => fetchStarWars(searchTerm, entityType),
    enabled: searchTerm.length > 0,
  });

  const handleSearch = () => {
    if (query.length < 2) {
      setValidationError('Search query must be at least 2 characters long');
      return;
    }
    setValidationError('');
    setSearchTerm(query);
  };

  const toggleFavorite = (entity: StarWarsEntity) => {
    const isFav = favorites.some(f => f.id === entity.id && f.type === entity.type);
    const newFavorites = isFav
      ? favorites.filter(f => !(f.id === entity.id && f.type === entity.type))
      : [...favorites, {id: entity.id, type: entity.type, name: entity.name || entity.title || 'Unknown'}];
    setFavorites(newFavorites);
    localStorage.setItem('starWarsFavorites', JSON.stringify(newFavorites));
  };

  return (
    <div className="container mx-auto p-8">
      <h1 className="text-2xl font-bold mb-4">Star Wars Information Viewer</h1>

      <div className="mb-4">
        <label className="mr-4">
          <input
            type="radio"
            value="people"
            checked={entityType === 'people'}
            onChange={(e) => setEntityType(e.target.value as 'people')}
          />
          Characters
        </label>
        <label>
          <input
            type="radio"
            value="films"
            checked={entityType === 'films'}
            onChange={(e) => setEntityType(e.target.value as 'films')}
          />
          Films
        </label>
      </div>

      <div className="mb-6">
        <input
          type="text"
          placeholder={`Search ${entityType === 'people' ? 'characters' : 'films'} (e.g., Luke, Empire)`}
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

      <div className="mb-6">
        <h2 className="text-lg font-semibold">Favorites</h2>
        {favorites.length === 0 ? (
          <p>No favorites yet.</p>
        ) : (
          <ul className="list-disc pl-5">
            {favorites.map(fav => (
              <li key={`${fav.type}-${fav.id}`}>
                <Link href={`/starwars/${fav.type}/${fav.id}`} className="text-blue-500 hover:underline">
                  {fav.name}
                </Link>
              </li>
            ))}
          </ul>
        )}
      </div>

      {isLoading && <p>Loading...</p>}
      {validationError && <p className="text-red-500">{validationError}</p>}
      {error && <p className="text-red-500">Error: {(error as Error).message}</p>}
      {data && (
        <div className="space-y-4">
          {data.entities.map((entity) => (
            <div key={entity.id} className="border rounded-lg p-4 shadow-sm">
              <h3 className="font-bold">{entity.name || entity.title}</h3>
              <button
                onClick={() => toggleFavorite(entity)}
                className={`px-2 py-1 rounded ${favorites.some(f => f.id === entity.id && f.type === entity.type) ? 'bg-yellow-500 text-white' : 'bg-gray-200'}`}
              >
                {favorites.some(f => f.id === entity.id && f.type === entity.type) ? 'Unfavorite' : 'Favorite'}
              </button>
              <Link href={`/starwars/${entityType}/${entity.id}`} className="ml-4 text-blue-500 hover:underline">
                View Details
              </Link>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}