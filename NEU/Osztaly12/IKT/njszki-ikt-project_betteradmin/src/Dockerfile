# BetterAdmin szerver (Express API + a website mappa statikus kiszolgálása).
# Build a src mappából, mert az index.js a ../website mappát szolgálja ki:
#   docker build -t betteradmin-server .
#   docker run -d -p 3000:3000 -v betteradmin-data:/app/server/data betteradmin-server
FROM node:22-alpine

WORKDIR /app/server

COPY server/package.json server/package-lock.json ./
RUN npm ci --omit=dev

COPY server/index.js ./
COPY server/data ./data
COPY website /app/website

EXPOSE 3000

CMD ["node", "index.js"]
