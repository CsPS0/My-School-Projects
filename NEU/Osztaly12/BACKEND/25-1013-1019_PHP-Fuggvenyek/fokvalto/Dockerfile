# Build a feladat gyökérmappájából (ahol a functions és fokvalto mappák vannak):
#   docker build -t sc/fokvalto -f fokvalto/Dockerfile .
FROM php:8.2-cli-alpine

WORKDIR /app

COPY functions/fuggvenyek.php functions/
COPY fokvalto/fokvalto.php fokvalto/

WORKDIR /app/fokvalto

ENTRYPOINT ["php", "fokvalto.php"]
