<?php
$a = $argv[1];
$b = $argv[2];
$c = $argv[3];
if ($a + $b > $c && $a + $c > $b && $b + $c > $a) {
    $kerulet = $a + $b + $c;
    $s = $kerulet / 2;
    $terulet = sqrt($s * ($s - $a) * ($s - $b) * ($s - $c));
    echo "T=" . round($terulet, 3) . "\n";
    echo "K=" . round($kerulet, 3) . "\n";
} else {
    echo "A háromszög nem szerkeszthető meg.\n";
}
?>
