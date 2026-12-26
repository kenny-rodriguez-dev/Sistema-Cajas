'use client';

import { usePathname } from 'next/navigation';

// Captura las rutas que no existen y muestra un aviso en vez de un 404.
export default function EnConstruccionPage() {
    const pathname = usePathname();

    return (
        <main className="p-8">
            <h1 className="text-2xl font-bold mb-2">En construcción</h1>
            <p className="text-gray-600">
                La pantalla <code className="bg-gray-200 px-2 py-1 rounded">{pathname}</code> se
                construye en una rebanada siguiente.
            </p>
        </main>
    );
}