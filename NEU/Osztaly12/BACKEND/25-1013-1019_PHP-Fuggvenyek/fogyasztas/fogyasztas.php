<?php

// 1. Hozzon létre egy függvényt fogyasztas néven. A függvénynek két paramétere van:
// • km a legutóbbi tankolás óta megtett út kilométerben (egész)
// • liter a jelenlegi tankolásnál hány litert tankoltak (valós)
// A függvény határozza meg az átlagfogyasztást, az eredményt két tizedesre kerekítve adja vissza. Az
// átlagfogyasztás azt határozza meg, hogy 100 km megtételéhez hány liter üzemanyagot használ fel az
// autó.
function fogyasztas(int $km, float $liter): float {
    if ($km <= 0) {
        return 0.0; // Vagy dobjon kivételt
    }
    return round(($liter / $km) * 100, 2);
}

// 2. Hozzon létre egy fájlt fogyasztas.php néven. A fájlnak három bemenete van.
// • Mennyi volt a kilométer óra állás a legutóbbi tankoláskor
// • Mennyi a kilométer óra állása jelenleg
// • Most hány litert sikerült tankolni a járműbe
// Az első két adatból kiszámítható, hogy mennyit tett meg az autó, ennek a felhasználásával és a tankolt
// mennyiségből megállapítható az átlagfogyasztás. Az eredményeket a minta szerint jelenítse meg!

if ($argc < 4) {
    echo "Használat: php fogyasztas.php <előző óraállás> <mostani óraállás> <tankolt üzemanyag>\n";
    exit(1);
}

$elozoOrallas = (int)$argv[1];
$mostaniOrallas = (int)$argv[2];
$tankoltUzemanyag = (float)$argv[3];

$megtettUt = $mostaniOrallas - $elozoOrallas;
$atlagFogyasztas = fogyasztas($megtettUt, $tankoltUzemanyag);

echo "Előző óraállás: " . number_format($elozoOrallas, 0, '.', ' ') . " km\n";
echo "Mostani óraállás: " . number_format($mostaniOrallas, 0, '.', ' ') . " km\n";
echo "Megtett út: " . number_format($megtettUt, 0, '.', ' ') . " km\n";
echo "Tankolt üzemanyag: " . $tankoltUzemanyag . " liter\n";
echo "Átlagfogyasztás: " . number_format($atlagFogyasztas, 2, '.', '') . " liter/100km\n";

?>
