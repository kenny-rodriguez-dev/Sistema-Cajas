'use client';

import { useEffect } from 'react';
import { useRouter } from 'next/navigation';
import { leerSesion } from '@/lib/sesion';

// Página de inicio.
export default function Home() {
  const router = useRouter();

  useEffect(() => {
    const sesion = leerSesion();
    // Con sesión va a bienvenida. Si no, al login.
    router.replace(sesion ? '/bienvenida' : '/login');
  }, [router]);

  return (
    <main className="min-h-screen flex items-center justify-center text-gray-500">
      Cargando...
    </main>
  );
}