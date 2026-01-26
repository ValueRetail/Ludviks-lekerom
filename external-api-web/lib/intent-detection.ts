// Simple Levenshtein distance for fuzzy matching
function levenshteinDistance(a: string, b: string): number {
  const matrix = Array(b.length + 1).fill(null).map(() => Array(a.length + 1).fill(null));

  for (let i = 0; i <= a.length; i++) matrix[0][i] = i;
  for (let j = 0; j <= b.length; j++) matrix[j][0] = j;

  for (let j = 1; j <= b.length; j++) {
    for (let i = 1; i <= a.length; i++) {
      const indicator = a[i - 1] === b[j - 1] ? 0 : 1;
      matrix[j][i] = Math.min(
        matrix[j][i - 1] + 1,     // deletion
        matrix[j - 1][i] + 1,     // insertion
        matrix[j - 1][i - 1] + indicator // substitution
      );
    }
  }

  return matrix[b.length][a.length];
}

function fuzzyMatch(query: string, target: string, maxDistance: number = 2): boolean {
  return levenshteinDistance(query.toLowerCase(), target.toLowerCase()) <= maxDistance;
}

export function detectToolIntent(query: string): 'weather' | 'company' | 'starwars' | null {
  // First try enhanced regex with common misspellings
  if (/\b(wea[th]er|weathr|wether|temp|forecast|°C|°F|rain|snow|wind|humid|climate)\b/i.test(query)) {
    return 'weather';
  }

   if (/\b(compan[y]|busines|business|organization|org.*(?:number|nr|#)|brreg|elkjop|telenor|equinor|\b\d{9}\b)\b/i.test(query)) {
     return 'company';
   }

  // Check for character movie queries first
  if (/\b(which|what)\s+(movies?|films?|episodes?)\s+(?:was|were|is|are|did|does)\s+(.+?)\s+in\b/i.test(query)) {
    return { query: RegExp.$4.trim(), entityType: 'character_movies' };
  }

  if (/\b(star.?wars?|jedi|sith|force|skywalker|vader|yoda|luke|leia|han|chewbacca|darth|lightsaber|r2-d2|c3po|c-3po|anakin|obi-wan|padme|palpatine|boba|fett|charactr|starwar|movie|film|episode|phantom|menace|attack|clones|revenge|sith|empire|strikes|back|jedi|force|awakens|last|hope|return|rise|skywalker|new hope|a new hope)\b/i.test(query)) {
    return 'starwars';
  }

  // Fallback to fuzzy matching for words in the query
  const words = query.toLowerCase().split(/\s+/).filter(word => word.length > 2);
  for (const word of words) {
    if (fuzzyMatch(word, 'weather') || fuzzyMatch(word, 'temperature') || fuzzyMatch(word, 'forecast')) {
      return 'weather';
    }
    if (fuzzyMatch(word, 'company') || fuzzyMatch(word, 'business') || fuzzyMatch(word, 'organization')) {
      return 'company';
    }
    if (fuzzyMatch(word, 'starwars') || fuzzyMatch(word, 'character') || fuzzyMatch(word, 'jedi') || fuzzyMatch(word, 'sith')) {
      return 'starwars';
    }
  }

  return null; // No tool - use normal AI
}

export function extractToolArgs(intent: string, query: string): any {
  switch (intent) {
    case 'weather':
      // Extract location: "weather in Oslo" -> "Oslo"
      const locationMatch = query.match(/(?:in|at|for|weather.*(?:in|at|for))\s+([A-Za-z\s,]+?)(?:\?|$|weather|temperature)/i);
      return locationMatch ? { location: locationMatch[1].trim() } : { location: 'Oslo' };

    case 'company':
      // Check for org number patterns first
      const orgNumberMatch = query.match(/\b(\d{9})\b/);
      if (orgNumberMatch) {
        return { query: orgNumberMatch[1], action: 'info' };
      }

      // Check for explicit org number references
      const orgRefMatch = query.match(/(?:org(?:anization)?\s*(?:number|nr|#)?\s*:?\s*)(\d{9})/i);
      if (orgRefMatch) {
        return { query: orgRefMatch[1], action: 'info' };
      }

      // Extract company name for search
      const companyMatch = query.match(/(?:about|info|search|find|get|tell me about)\s+(?:company\s+)?(.+?)(?:\s+(?:org|in)|\?|$)/i);
      const extractedQuery = companyMatch ? companyMatch[1].trim() : query.replace(/^(?:search|find|get|tell me about)\s+/i, '');

      // Check if extracted query is an org number
      if (/^\d{9}$/.test(extractedQuery)) {
        return { query: extractedQuery, action: 'info' };
      }

      return { query: extractedQuery, action: 'search' };

    case 'starwars':
      // Detect character movie queries: "which movies was [character] in?"
      const isCharacterMoviesQuery = /\b(which|what)\s+(movies?|films?|episodes?)\s+(?:was|were|is|are|did|does)\s+(.+?)\s+in\b/i.test(query);
      if (isCharacterMoviesQuery) {
        const match = query.match(/\b(which|what)\s+(movies?|films?|episodes?)\s+(?:was|were|is|are|did|does)\s+(.+?)\s+in\b/i);
        return {
          query: match[4].trim(), // character name
          entityType: 'character_movies' // special type for character movie queries
        };
      }

      // Detect movie-specific terms
      const isMovieQuery = /\b(movie|film|episode|phantom|menace|attack|clones|revenge|sith|empire|strikes|back|jedi|force|awakens|last|hope|return|rise|skywalker|new hope|a new hope)\b/i.test(query);

      // Detect cross-reference queries (character movies) - legacy check
      const isCharacterMovieQuery = /\b(movies?|films?|episodes?|appeared in|played in|featured in)\b/i.test(query) && /\b(luke|leia|han|vader|yoda|skywalker|jedi|sith|anakin|obi-wan)\b/i.test(query);

      // Extract entity name/title
      const entityMatch = query.match(/(?:about|tell me about|who is|search|what|which)\s+(.+?)(?:\?|$)/i);
      const entityQuery = entityMatch ? entityMatch[1].trim() : query.replace(/^(?:tell me about|search|what|which)\s+/i, '');

      // Determine entity type based on query analysis
      let entityType = 'people'; // default to characters
      if (isMovieQuery && !isCharacterMovieQuery) {
        entityType = 'films';
      }

      return { query: entityQuery, entityType };
}
}