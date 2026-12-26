# Dependencias
FROM node:22-alpine AS dependencias

WORKDIR /app

COPY package.json package-lock.json* ./
# npm ci instala las versiones exactas del package-lock.
RUN npm ci

# Compilación
FROM node:22-alpine AS compilacion
WORKDIR /app

COPY --from=dependencias /app/node_modules ./node_modules
COPY . .

ARG NEXT_PUBLIC_API_URL
# La URL queda fija al compilar. Si cambia, hay que volver a crear la imagen.
ENV NEXT_PUBLIC_API_URL=$NEXT_PUBLIC_API_URL

RUN npm run build

# Imagen final
FROM node:22-alpine AS final
WORKDIR /app

ENV NODE_ENV=production

COPY --from=compilacion /app/public ./public
COPY --from=compilacion /app/.next/standalone ./
# standalone solo lleva los paquetes que se usan.
COPY --from=compilacion /app/.next/static ./.next/static

EXPOSE 3000
ENV PORT=3000
# Para que acepte conexiones desde fuera del contenedor.
ENV HOSTNAME=0.0.0.0

CMD ["node", "server.js"]