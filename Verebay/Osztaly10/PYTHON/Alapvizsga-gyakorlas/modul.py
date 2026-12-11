import random


#-------------------------------------------------------------------------
# 1. feladat: jelszógenerálás
def feladat01() -> None:
    vnev:str = input('Kérem a vezetéknevét: ')
    knev:str = input('Kérem a keresztnevét: ')
    szamok:int = random.randint(100, 999)
    password:str = vnev[:2].lower() + knev[-2:].upper() + str(szamok)

    print(f'Generált jelszó: {password}')


#-------------------------------------------------------------------------
# 2. feladat: ábra rajzolása
def jo_meret(szam:int) -> bool:
    return 0 < szam < 10 and szam % 2 == 1

def jo_koordinata(szam:int, meret:int) -> bool:
    return 1 <= szam <= meret

def abra(meret:int, x:int, y:int) -> None:
    for sor in range(1, meret + 1):
        for oszlop in range(1, meret + 1):
            if sor == y and oszlop == x:
                print('x', end=' ')
            else:
                print('.', end=' ')
        print()

def feladat02() -> None:
    szam:int = int(input('Rajzméret (páratlan 1-10): '))
    while not jo_meret(szam):
        szam = int(input('Rajzméret (páratlan 1-10): '))

    x:int = int(input(f'x koordináta: (1-{szam}): '))
    y:int = int(input(f'y koordináta: (1-{szam}): '))

    if jo_koordinata(x, szam) and jo_koordinata(y, szam):
        abra(szam, x, y)
    else:
        print('HIBA: Nem megfelelő bemeneti érték!')


#-------------------------------------------------------------------------
# 3. feladat: Nobel-díjasok
class Dijazott:
    def __init__(self, sor:str) -> None:
        v:list[str] = sor.strip().split('\t')
        self.ev:int = int(v[0])
        self.nev:str = v[1]
        self.orszag:str = v[2]

def beolvas(fajlnev:str) -> list[Dijazott]:
    dijazottak:list[Dijazott] = []
    with open(fajlnev, 'r', encoding='utf-8') as file:
        for sor in file:
            if sor.strip() != '':
                dijazottak.append(Dijazott(sor))
    return dijazottak

def orszag_db(dijazottak:list[Dijazott], orszag:str) -> int:
    db:int = 0
    for d in dijazottak:
        if d.orszag == orszag:
            db += 1
    return db

def orszag_dijazottai(dijazottak:list[Dijazott], orszag:str) -> list[Dijazott]:
    talalat:list[Dijazott] = []
    for d in dijazottak:
        if d.orszag == orszag:
            talalat.append(d)
    return talalat

def tobb_dijas_evek(dijazottak:list[Dijazott]) -> list[int]:
    evek:list[int] = []
    for i in range(1, len(dijazottak)):
        ev:int = dijazottak[i].ev
        if ev == dijazottak[i - 1].ev and ev not in evek:
            evek.append(ev)
    return evek

def feladat03() -> None:
    dijazottak:list[Dijazott] = beolvas('gyak/dijazottak.txt')

    print(f'Az állomány {len(dijazottak)} díjazottat tartalmaz.')
    print(f'Svéd díjazott összesen {orszag_db(dijazottak, "Svédország")} alkalommal volt.')

    orszag:str = input('Adja meg egy ország nevét: ')
    talalat:list[Dijazott] = orszag_dijazottai(dijazottak, orszag)
    if len(talalat) == 0:
        print('\tebből az országból nincs díjazott')
    else:
        print('\tA bekért ország díjazottjai:')
        for d in talalat:
            print(f'\t{d.ev}. évben: {d.nev}')

    magyar:Dijazott = orszag_dijazottai(dijazottak, 'Magyarország')[0]
    print(f'{magyar.nev} {magyar.ev}. évben kapta a díjat.')

    evek:list[int] = tobb_dijas_evek(dijazottak)
    with open('tobb_dij.txt', 'w', encoding='utf-8') as file:
        file.write(','.join(str(ev) for ev in evek))
