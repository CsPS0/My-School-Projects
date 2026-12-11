#!/bin/sh
# 6. feladat: az összes "date" nevű konténer (date01, date02, ...) törlése egy paranccsal.
# A képernyőképen a docker rm $(docker ps -a -q --filter 'name=date') azért adott hibát,
# mert addigra már nem volt ilyen nevű konténer, így a docker rm paraméter nélkül futott.
# Az xargs -r csak akkor futtatja a docker rm-et, ha van találat; a -f a futó konténereket is leállítja.

docker ps -a -q --filter "name=date" | xargs -r docker rm -f
