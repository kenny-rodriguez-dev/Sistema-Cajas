import type { NextConfig } from 'next';

const nextConfig: NextConfig = {
  // Genera un servidor listo para Docker.
  output: 'standalone',
};

export default nextConfig;