"use strict"

//2.1
const VAT = 0.27;
//2.2
let nev = window.prompt("Add meg pls egy árucikk nevét: ")
let ar = parseInt(window.prompt("Add meg az utóbbi árucikkednek az árát: "))

while (isNaN(ar)) {
    ar = parseInt(window.prompt("Kérlek érvényes számot adj meg: "))
}
//2.3
let AFA = (ar + ar * VAT);
//2.4
console.log("Árucikk neve = ", nev)
console.log("Árucikk nettó ára = ", ar)
console.log("Árucikk bruttó ára (ÁFA-val) = ", Math.round(AFA))
