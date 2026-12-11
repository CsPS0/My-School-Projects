"use strict";

function sortArr(arr=[2, 5, 3, 7, 4]){
    return arr.sort(function(a, b){return a-b})
}
// nézze meg mit ad vissza a meghívás: console.log(sortArr())
//Innentől lefelé írjon

//1. számok bekérése, amíg számot ad meg a felhasználó (üres vagy nem szám bevitelnél vége)
let szamokTomb = []
let bekertSzam = parseFloat(window.prompt("Adj meg egy számot! (befejezéshez hagyd üresen)"))
while (!isNaN(bekertSzam)) {
    szamokTomb.push(bekertSzam)
    bekertSzam = parseFloat(window.prompt("Adj meg egy számot! (befejezéshez hagyd üresen)"))
}

if (szamokTomb.length === 0) {
    console.log("Nem adtál meg számot!")
}
else {
    //2.
    let szamokSzorzata = 1
    for (let i = 0; i < szamokTomb.length; i++) {
        szamokSzorzata *= szamokTomb[i]
    }
    //3.
    console.log("A számok szorzata: ", szamokSzorzata)
    //4.
    let rendezett = sortArr(szamokTomb)
    let kozep = Math.floor(rendezett.length / 2)
    let szamokMedian = rendezett.length % 2 === 1
        ? rendezett[kozep]
        : (rendezett[kozep - 1] + rendezett[kozep]) / 2
    let szamokMedianKerekites = Math.round(szamokMedian * 100) / 100
    console.log("A számok mediánja: ", szamokMedianKerekites)
}
