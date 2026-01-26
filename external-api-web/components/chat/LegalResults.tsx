interface LegalResultsProps {
  data: {
    raw: string;
  };
}

export function LegalResults({ data }: LegalResultsProps) {
  // Simple parsing for legal results
  const lines = data.raw.split('\n').filter(l => l.trim());
  const entities = lines.slice(1).map(line => {
    const match = line.match(/^(.+?)\s*\(([^)]+)\)\s*-\s*(.+)$/);
    if (match) {
      return {
        name: match[1].trim(),
        type: match[2],
        details: match[3],
      };
    }
    return null;
  }).filter(Boolean);

  return (
    <div className="bg-purple-50 border border-purple-200 rounded-lg p-4">
      <h3 className="font-semibold text-purple-900 mb-2">Legal Information</h3>
      {entities.length === 0 ? (
        <p className="text-sm text-purple-700">No legal documents found</p>
      ) : (
        <div className="space-y-2">
          {entities.map((entity, index) => (
            <div key={index} className="bg-white rounded p-2 border">
              <div className="font-medium text-purple-900">{entity!.name}</div>
              <div className="text-sm text-purple-700">Type: {entity!.type}</div>
              <div className="text-sm text-purple-600">{entity!.details}</div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}