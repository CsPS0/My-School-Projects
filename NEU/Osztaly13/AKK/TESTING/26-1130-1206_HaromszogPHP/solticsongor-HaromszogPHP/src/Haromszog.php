<?php

class Haromszog
{
    public static function megszerkesztheto(float $a, float $b, float $c): bool
    {
        return $a + $b > $c && $a + $c > $b && $b + $c > $a;
    }
}
