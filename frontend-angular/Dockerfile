# Compilación
FROM node:22-alpine AS compilacion

WORKDIR /app

COPY package.json package-lock.json ./
# Primero las dependencias, para que Docker las guarde en caché.
RUN npm ci

COPY . .

RUN npx ng build --configuration production

# Imagen final: solo nginx con los archivos compilados.
FROM nginx:alpine AS final

COPY nginx.conf /etc/nginx/conf.d/default.conf

COPY --from=compilacion /app/dist/frontend-angular/browser /usr/share/nginx/html

EXPOSE 80