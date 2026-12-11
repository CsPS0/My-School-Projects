"use strict"

//3.1 számok bekérése, amíg a felhasználó számot ad meg (üres vagy nem szám bevitelnél vége)
let tomb = []
let szam = parseFloat(window.prompt("Adj meg egy számot (befejezéshez hagyd üresen): "))

while (!isNaN(szam)) {
    tomb.push(szam)
    szam = parseFloat(window.prompt("Adj meg még egy számot (befejezéshez hagyd üresen): "))
}
//3.2
let osszeg = 0
for (let i = 0; i < tomb.length; i++) {
    osszeg+=tomb[i]
}

//3.3
console.log("A számok összege: ", osszeg)

//3.4
if (tomb.length > 0) {
    const atlag = osszeg / tomb.length
    console.log("A számok átlaga: ", Math.round(atlag * 100) / 100)
}
else {
    console.log("Nem adtál meg számot, nincs átlag.")
}
