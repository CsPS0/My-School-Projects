# OOP tervezés, lambda gyakorlás 1

## Repák: UML osztálydiagramok

A `Repak.pdf` a `Repa` és a `Nyul` osztály UML diagramját kéri. A diagram a `Repak/Repak` projekt kódja alapján készült.

```mermaid
classDiagram
    class Repa {
        -minoseg : double
        +Kor : int «get; private set»
        +Tap : int «get; init»
        +Minoseg : double «get; set» [0..1]
        +Fajta : string «get; init»
        +TapErtek : double «get» = Tap * Minoseg
        +Repa()
        +Repa(fajta : string)
        +Informacio() void
        +Tick(ertek : int, csokkenes : double) bool
    }

    class Nyul {
        -ugyesseg : double
        +Kor : int «get; private set»
        +Nem : string «get; init»
        +Jollakottsag : int «get; private set»
        +Ugyesseg : double «get; set» [0..0,5]
        +Esely : double «get»
        +Nyul()
        +Nyul(ugyesseg : double)
        +Informacio() void
        +Eszik(etelMennyiseg : int) bool
    }
```
