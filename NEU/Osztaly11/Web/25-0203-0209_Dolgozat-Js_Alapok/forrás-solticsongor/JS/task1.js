"use strict"

//1.
function randomFloat(alsoHatar = 69, felsoHatar = 420) {
    let randomSzam = Math.random() * (felsoHatar - alsoHatar) + alsoHatar;
    let kerekitettSzam = Math.round(randomSzam * 100) / 100
    console.log("A generált szám: ", kerekitettSzam)
    return kerekitettSzam
}

randomFloat()

//2.
let szam1 = parseFloat(window.prompt("Adj meg egy számot: "))
let szam2 = parseFloat(window.prompt("Adj meg még egy számot: "))

if (isNaN(szam1) || isNaN(szam2)) {
    window.alert("Érvényes számokat adj meg!")
}

else if (szam1 > szam2) {
    window.alert("A felső határnak nagyobbnak kell lennie, mint az alsó határ!")
}

else {
    let randomGeneralt = randomFloat(szam1, szam2)
    window.alert("A létrehozott random float: " + randomGeneralt)
}
