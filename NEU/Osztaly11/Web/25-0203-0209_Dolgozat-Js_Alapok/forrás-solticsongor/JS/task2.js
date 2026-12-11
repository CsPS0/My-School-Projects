"use strict"

//1.
const DISCOUNT = 0.15;
//2.
let termekNev
do {
    termekNev = window.prompt("Adj meg egy termék nevet!")
} while (termekNev === null || termekNev.trim() === "")
let termekAr
do {
    termekAr = parseFloat(window.prompt("Add meg a terméked árát!"))
} while (isNaN(termekAr) || termekAr < 0)
//3.
let kedvezmenyesAr = termekAr - termekAr * DISCOUNT
//4.
console.log("A(z) " + termekNev + " kedvezményes ára: " + Math.round(kedvezmenyesAr) + " forint")
