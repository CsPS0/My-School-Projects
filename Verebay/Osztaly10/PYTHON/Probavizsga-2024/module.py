from random import choice
import math

#-------------------------------------------------------------------------
                                                                        #|
def feldadat01() -> None:                                               #|
    nev:str = input('írja be a nevét: ')                               #|
    kor:str = input('írja be a születési évét: ')                         #|
    jelek:list[str] = ['#', '&', '@', '%', '!',]                        #|
                                                                        #|
    p1:str = nev[:4].capitalize()                                       #|
    p2:str = kor[2:]                                                    #|
    p3:str = f'{choice(jelek)}{choice(jelek)}'                          #|
                                                                        #|
    print(f'generált jelszó: {p1}{p2}{p3}')                              #|
#-------------------------------------------------------------------------

def feladat02() -> None:
    meret:int = 0
    while meret < 5 or meret > 15:
        meret:int = int(input('írjon be egy [5, 15] közötti egész számot: '))

    hely:int = int(input(f'írjon be egy [0, {meret}) közötti indexet: '))

    if hely < 0 or hely >= meret:
        print('hibás input!')
    else:
        abc:str = 'abcdefghijklmnopqrstuvwxyz'
        for index in range(meret):
            if index == hely: print('#', end=' ')
            else: print(abc[index], end=' ')
        print()
        tipp:str = input('melyik betű lehet a "#" helyén?: ')
        if tipp == abc[hely]:
            print('helyes!')
        else:
            print(f'nem, a helyes válasz: {abc[hely]}')

#-------------------------------------------------------------------------
class Dijazott:
        def __init__(self, sor:str) -> None:
            v:list[str] = sor.strip().split(';')
            self.ev:int = int(v[0])
            self.nev:str = v[1]
            self.orszag = v[2]

def beolvas(fajlnev:str) -> list[Dijazott]:
    dijazottak:list[Dijazott] = []
    file = open(fajlnev, 'r', encoding='utf-8')
    for sor in file:
        if sor.strip() != '':
            dijazottak.append(Dijazott(sor))
    file.close()
    return dijazottak

def feladat03() -> None:
    dijazottak:list[Dijazott] = beolvas('dijazottak.txt')

    print(f'3.1: az állomány {len(dijazottak)} díjazottat tartalmaz')

    sved:int = 0
    for d in dijazottak:
        if d.orszag == 'Svédország':
            sved += 1
    print(f'3.2: összesen {sved} alkalommal volt svéd díjazott')

    orszag:str = input('3.3: adja meg egy ország nevét: ')
    evek:list[int] = []
    for d in dijazottak:
        if d.orszag == orszag:
            evek.append(d.ev)
    if len(evek) == 0:
        print('\tebből az országból nincs díjazott')
    else:
        print('\ta következő években volt díjazott:')
        print('\t' + ' '.join(str(ev) for ev in evek))

    leghosszabb:Dijazott = dijazottak[0]
    for d in dijazottak:
        if len(d.nev) > len(leghosszabb.nev):
            leghosszabb = d
    print('3.4: a leghosszabb nevű díjazott:')
    print(f'\t{leghosszabb.nev}')
