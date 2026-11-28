FROM node:24-alpine AS build
WORKDIR /app
COPY package.json package-lock.json ./
RUN npm ci
COPY . .
RUN npm run build

FROM nginx:1.29-alpine AS runtime
COPY nginx.conf /etc/nginx/templates/default.conf.template
ENV API_URL=http://api:8080
COPY --from=build /app/dist/web/browser /usr/share/nginx/html
EXPOSE 80
