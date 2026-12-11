<?php
namespace Acme\Kozlekedes;
use Stringable;
class Roller extends Jarmu implements Stringable
{

    protected int $kerekekSzama;

    public function __construct(string $gyarto, string $tipus, string $szin, int $kerekekSzama){
        parent::__construct($gyarto, $tipus, $szin);
        $this->kerekekSzama = $kerekekSzama;
    }

    public function getKerekekSzama(){
        return $this->kerekekSzama;
    }

    public function __tostring(){
        return $this->kerekekSzama . " kerékkel ellátott ". $this->gyarto ." által gyártott " 
        . $this->szin . " " . $this->tipus. " roller.";
    }
    public function toArray(): array {
        return [
            'gyarto' => $this->getGyarto(),
            'tipus'  => $this->getTipus(),
            'szin'   => $this->getSzin(),
            'kerekekSzama'  => $this->getKerekekSzama()
        ];
    }
}

?>