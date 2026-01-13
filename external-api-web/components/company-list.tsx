import Link from 'next/link';
import { Company } from '../types';

interface CompanyListProps {
  companies: Company[];
}

export default function CompanyList({ companies }: CompanyListProps) {
  if (!companies || companies.length === 0) {
    return <p>No companies found.</p>;
  }
  return (
    <div className="space-y-4">
      {companies.map((company, index) => (
        <div key={index} className="border rounded-lg p-4 shadow-sm hover:shadow-md transition-shadow">
          <h3 className="font-bold text-lg">{company.name}</h3>
          <p className="text-gray-600">Org Number: {company.organizationNumber}</p>
          {company.address && <p className="text-gray-600">Address: {company.address}</p>}
          <Link
            href={`/companies/${company.id}`}
            className="inline-block mt-2 text-blue-500 hover:underline"
          >
            View Details
          </Link>
        </div>
      ))}
    </div>
  );
}