"use strict"

//1.1 feladat
let alsohatar = 1;
let felsohatar = 10;

function random(alsohatar, felsohatar) {
    let toPut = Math.floor(Math.random() * (felsohatar - alsohatar + 1) + alsohatar)
    console.log(toPut)
    return toPut
}

random(alsohatar, felsohatar)

//1.2 feladat
document.getElementById('feladat2').addEventListener('click', function() {
    var ahsz = parseInt(window.prompt("Add meg az alsóhatárt: "))
    var fhsz = parseInt(window.prompt("Add meg a felsőhatárt: "))

    if (isNaN(ahsz) || isNaN(fhsz)) {
        window.alert("Érvényes számokat adj meg!")
        return
    }
    if (ahsz > fhsz) {
        window.alert("A felső határnak nagyobbnak kell lennie, mint az alsó határ!")
        return
    }

    var chosenValue = random(ahsz, fhsz);

    window.alert("A két szám közötti random eredmény: " + chosenValue)
});
