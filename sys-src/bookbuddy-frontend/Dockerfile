# Build-Stage
FROM node:24-alpine AS builder

WORKDIR /app

COPY BookBody/package*.json ./
RUN npm ci

COPY BookBody/. .
RUN npm run build

# Runtime-Stage
FROM node:24-alpine

WORKDIR /app

RUN npm install -g serve

COPY --from=builder /app/dist ./dist

USER node

EXPOSE 3000

CMD ["serve", "-s", "dist", "-l", "3000"]
