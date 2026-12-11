#a feladat

nevek = ["Tivadar", "Töhötöm", "Csontos", "Etele", "Huba"]
print(nevek)

#b feladat

magassagok = []
for i in range(5):
    magassag = int(input(f"Kérem adja meg a(z) {i+1}. ember magasságát (cm-ben): "))
    magassagok.append(magassag)
print(magassagok)

#c feladat

atlag_magassag = sum(magassagok) / len(magassagok)
print("Az 5 ember átlagmagassága:", atlag_magassag, "cm")

#d feladat

eredeti_nevek = nevek.copy()
nevek.sort()
print(nevek)

#e feladat

emberek = sorted(zip(magassagok, eredeti_nevek))
legmagasabb = emberek[-1]
print("A legmagasabb ember", legmagasabb[1] + ",", legmagasabb[0], "cm magas.")
print("Az emberek magasság szerint növekvő sorrendben:", [nev for magassag, nev in emberek])