import random

#8. feladat

utalasok = []
for i in range(12):
    utalas = int(input(f"Kérem a(z) {i+1}. nap átutalásainak számát: "))
    utalasok.append(utalas)

napi_atlag = sum(utalasok) / len(utalasok)
atlag_feletti_napok = len([x for x in utalasok if x > napi_atlag])
print("Az átutalások napi átlaga:", round(napi_atlag, 2))
print("Ennyi napon haladta meg az átutalások száma az átlagot:", atlag_feletti_napok)

#9. feladat

rendszamok = []
sebessegek = []
while len(rendszamok) < 10:
    rendszam = input("Kérem a jármű rendszámát (üres = vége): ")
    if rendszam == "":
        break
    sebesseg = int(input("Kérem a jármű sebességét (km/h): "))
    rendszamok.append(rendszam)
    sebessegek.append(sebesseg)

volt_gyorshajto = False
for i in range(len(rendszamok)):
    if sebessegek[i] > 90:
        print("Gyorshajtó:", rendszamok[i], "-", sebessegek[i], "km/h")
        volt_gyorshajto = True
if not volt_gyorshajto:
    print("Nem volt gyorshajtó.")

#10. feladat

nev = ["Anna", "Bence", "Csilla", "Dávid", "Emese", "Ferenc", "Gergő", "Hanna", "István", "Júlia"]
ido = [random.randint(0, 9) for _ in range(10)]
print(nev)
print(ido)

#a
print("Átlagosan ennyi órát interneteznek:", sum(ido) / len(ido))

#b
print("Két óránál többet internetező diákok száma:", len([x for x in ido if x > 2]))

#c
if 0 in ido:
    print("Van olyan diák, aki egy órát sem internetezik.")
else:
    print("Nincs olyan diák, aki egy órát sem internetezik.")

#11. feladat

tomb = [i * i % 6 for i in range(40)]
print("A tömb elemei:", tomb)

parosak = len([x for x in tomb if x % 2 == 0])
paratlanok = len(tomb) - parosak
if parosak > paratlanok:
    print("Páros elemből van több.")
elif paratlanok > parosak:
    print("Páratlan elemből van több.")
else:
    print("Ugyanannyi páros és páratlan elem van.")

#12. feladat

ajtok = [False] * 101  # False = zárva, az 1-100. indexeket használjuk
for szolga in range(1, 101):
    for cella in range(szolga, 101, szolga):
        ajtok[cella] = not ajtok[cella]

nyitva = [cella for cella in range(1, 101) if ajtok[cella]]
print("Nyitva maradt cellák:", nyitva)
