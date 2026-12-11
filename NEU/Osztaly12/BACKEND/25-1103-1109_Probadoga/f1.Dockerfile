# docker build -t sc/f1 -f f1.Dockerfile .
# docker run --rm sc/f1 vb
FROM php:8.4.8-cli-alpine3.22
RUN adduser -D -u 1000 phpdocker
WORKDIR /app
COPY adatok.php f1.php ./
USER phpdocker
ENTRYPOINT ["php", "f1.php"]
