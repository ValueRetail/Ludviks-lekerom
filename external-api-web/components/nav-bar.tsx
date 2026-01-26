'use client';

import Link from 'next/link';
import { useRouter } from 'next/navigation';
import { useState, useEffect } from 'react';

export default function NavBar() {
  const router = useRouter();
  const [isLoggedIn, setIsLoggedIn] = useState(false);

  useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect
    setIsLoggedIn(document.cookie.includes('token='));
  }, []);

  const handleLogout = () => {
    document.cookie = 'token=; path=/; expires=Thu, 01 Jan 1970 00:00:00 GMT';
    router.push('/login');
  };

  return (
    <nav className="bg-blue-600 p-4" suppressHydrationWarning>
      <div className="container mx-auto flex justify-between items-center">
        <Link href="/" className="text-white text-lg font-bold">
          External API Hub
        </Link>
        <div className="flex space-x-4" suppressHydrationWarning>
          <Link href="/weather" className="text-white hover:underline">
            Weather
          </Link>
          <Link href="/companies" className="text-white hover:underline">
            Companies
          </Link>
          <Link href="/starwars" className="text-white hover:underline">
            Star Wars
          </Link>
          <Link href="/chat" className="text-white hover:underline">
            Chat
          </Link>
          {isLoggedIn ? (
            <button onClick={handleLogout} className="text-white hover:underline">
              Logout
            </button>
          ) : (
            <Link href="/login" className="text-white hover:underline">
              Login
            </Link>
          )}
        </div>
      </div>
    </nav>
  );
}