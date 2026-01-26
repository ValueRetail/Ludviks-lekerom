interface CompanyListProps {
  data: {
    raw: string;
  };
}

export function CompanyList({ data }: CompanyListProps) {
  // Simple parsing - extract company info
  const lines = data.raw.split('\n').filter(l => l.trim());
  const companies = lines.slice(1).map(line => {
    const match = line.match(/^(.+?)\s*\(([^)]+)\)\s*-\s*(.+)$/);
    if (match) {
      return {
        name: match[1].trim(),
        orgNumber: match[2],
        address: match[3],
      };
    }
    return null;
  }).filter(Boolean);

  return (
    <div className="bg-green-50 border border-green-200 rounded-lg p-4">
      <h3 className="font-semibold text-green-900 mb-2">Company Search Results</h3>
      {companies.length === 0 ? (
        <p className="text-sm text-green-700">No companies found</p>
      ) : (
        <div className="space-y-2">
          {companies.map((company, index) => (
            <div key={index} className="bg-white rounded p-2 border">
              <div className="font-medium text-green-900">{company!.name}</div>
              <div className="text-sm text-green-700">Org #: {company!.orgNumber}</div>
              <div className="text-sm text-green-600">{company!.address}</div>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}