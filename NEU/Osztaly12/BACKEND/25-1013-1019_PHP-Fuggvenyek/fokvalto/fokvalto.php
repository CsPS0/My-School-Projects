<?php

require_once __DIR__ . '/../functions/fuggvenyek.php';

// 1-2. Az f2c és c2f függvények a functions/fuggvenyek.php fájlban találhatók.

// 3. Hozzon létre egy fájlt fokvalto.php néven. A fájlnak két bemeneti paramétere van, az átváltandó
// fok és a a mértékegység. A mértékegység függvényében alkalmazza a fuggvenyek.php fájlban
// található c2f és f2c függvényeket a sikeres átváltáshoz. Az eredmény két tizedesre kerekítse!
// Elfogadott mértékegységek: "c", "C", "celsius", Celsius, CELSIUS, "f", "F", "fahrenheit",
// "Fahrenheit", "FAHRENHEIT"

if ($argc < 3) {
    echo "Használat: php fokvalto.php <hőmérséklet> <mértékegység>\n";
    exit(1);
}

$temperature = (float)$argv[1];
$unit = mb_strtolower($argv[2]);

$result = 0;
$outputUnit = '';

switch ($unit) {
    case 'c':
    case 'celsius':
        $result = number_format(round(c2f($temperature), 2), 2, '.', '');
        $outputUnit = 'fahrenheit';
        echo "{$temperature} celsius = {$result} fahrenheit\n";
        break;
    case 'f':
    case 'fahrenheit':
        $result = number_format(round(f2c($temperature), 2), 2, '.', '');
        $outputUnit = 'celsius';
        echo "{$temperature} fahrenheit = {$result} celsius\n";
        break;
    default:
        echo "Ismeretlen mértékegység: {$argv[2]}\n";
        exit(1);
}

?>