<?php

use PHPUnit\Framework\TestCase;

require_once __DIR__ . '/../src/Haromszog.php';

class HaromszogTest extends TestCase
{
    public function testMegszerkesztheto(): void
    {
        $this->assertTrue(Haromszog::megszerkesztheto(3, 4, 5));
        $this->assertTrue(Haromszog::megszerkesztheto(2, 2, 2));
        $this->assertTrue(Haromszog::megszerkesztheto(2.5, 3.5, 4.5));
    }

    public function testCTulHosszu(): void
    {
        $this->assertFalse(Haromszog::megszerkesztheto(1, 2, 3));
        $this->assertFalse(Haromszog::megszerkesztheto(1, 2, 4));
    }

    public function testBTulHosszu(): void
    {
        $this->assertFalse(Haromszog::megszerkesztheto(1, 3, 2));
        $this->assertFalse(Haromszog::megszerkesztheto(1, 4, 2));
    }

    public function testATulHosszu(): void
    {
        $this->assertFalse(Haromszog::megszerkesztheto(3, 1, 2));
        $this->assertFalse(Haromszog::megszerkesztheto(4, 1, 2));
    }

    public function testNullaVagyNegativOldal(): void
    {
        $this->assertFalse(Haromszog::megszerkesztheto(0, 0, 0));
        $this->assertFalse(Haromszog::megszerkesztheto(0, 2, 2));
        $this->assertFalse(Haromszog::megszerkesztheto(-3, 4, 5));
        $this->assertFalse(Haromszog::megszerkesztheto(-3, -4, -5));
    }
}
