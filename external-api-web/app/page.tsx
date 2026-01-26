import Link from 'next/link';

export default function Home() {
  return (
    <div className="container mx-auto p-8">
      <h1 className="text-2xl font-bold mb-4">External API Hub Dashboard</h1>
      <p>Welcome to the External API Hub frontend. Use the navigation to explore weather, companies, and Star Wars information.</p>

      <div className="mt-8 grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
        <Link href="/weather" className="block p-4 border rounded-lg hover:bg-gray-50">
          <h2 className="font-semibold">Weather</h2>
          <p className="text-sm text-gray-600">Check global weather forecasts</p>
        </Link>
        <Link href="/companies" className="block p-4 border rounded-lg hover:bg-gray-50">
          <h2 className="font-semibold">Companies</h2>
          <p className="text-sm text-gray-600">Search Norwegian companies</p>
        </Link>
        <Link href="/starwars" className="block p-4 border rounded-lg hover:bg-gray-50">
          <h2 className="font-semibold">Star Wars</h2>
          <p className="text-sm text-gray-600">Explore Star Wars data</p>
        </Link>
        <Link href="/chat" className="block p-4 border rounded-lg hover:bg-gray-50 bg-blue-50 border-blue-200">
          <h2 className="font-semibold text-blue-900">MCP Chat</h2>
          <p className="text-sm text-blue-700">AI assistant with tool access</p>
        </Link>
      </div>
    </div>
  );
}
