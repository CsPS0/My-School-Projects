<?php
if (count($argv) < 3) {
    echo "Túl kevés paraméter\n";
} else if (count($argv) > 3) {
    echo "Túl sok paraméter\n";
} else if (!is_numeric($argv[1])) {
    echo "Hibás hőfok\n";
} else {
    $fok = $argv[1];
    $mertekegyseg = mb_strtolower($argv[2]);
    if ($mertekegyseg == "c" || $mertekegyseg == "celsius") {
        $eredmeny = $fok * 1.8 + 32;
        echo $fok . " celsius az " . $eredmeny . " fahrenheit.\n";
    } else if ($mertekegyseg == "f" || $mertekegyseg == "fahrenheit") {
        $eredmeny = ($fok - 32) / 1.8;
        echo $fok . " fahrenheit az " . $eredmeny . " celsius.\n";
    } else {
        echo "Hibás mértékegység\n";
    }
}
?>
