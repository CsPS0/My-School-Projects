# docker build -t sc/tancok -f tancok.Dockerfile .
# docker run --rm sc/tancok letszam
FROM php:8.4.8-cli-alpine3.22
RUN adduser -D -u 1000 phpdocker
WORKDIR /app
COPY adatok.php tanc.php ./
USER phpdocker
ENTRYPOINT ["php", "tanc.php"]
