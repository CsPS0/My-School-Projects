#150 tanárt föl kell vinni
#tantárgyakat is majd hozzárendelni a tanárokhoz hogy megad a nevét ezze l kiadva hogy mit tannít
from random import choice

tanarok:list[str] = ['Nagy Edit Orsolya', 'Baranyi Péter', 'Juhász Zoltán', 'Fertály Zita']
tantargyak:list[str] = ['Töri', 'Matek', 'Hittan', 'Tesi']

for tanar in tanarok:
    print(f'{tanar}: {choice(tantargyak)}')

input('Nyomj Entert a kilépéshez...')
