"use strict"
//1.
let daysInWeek = ["hétfő", "kedd", "szerda", "csütörtök", "péntek", "szombat", "vasárnap"]
//2.
let megadottNap = parseInt(window.prompt("Adj meg egy sorszámot a hétből (1-7)!"))
if (isNaN(megadottNap) || megadottNap < 1 || megadottNap > 7) {
    console.log("Érvénytelen nap!")
}
else {
    console.log("A nap neve:", daysInWeek[megadottNap - 1])
    //3.
    switch (megadottNap) {
        case 1: case 2: case 3: case 4: case 5: console.log("Hétköznap");break;
        case 6: case 7: console.log("Hétvége");break;
    }
    //4.
    switch (megadottNap % 2) {
        case 0: console.log("A nap sorszáma páros");break;
        case 1: console.log("A nap sorszáma páratlan");break;
    }
}
