import random

name = input('Írjon be egy egy nevet: ')

tantárgyak = ['Töri', 'Matek', 'Hittan', 'Tesi']

print(f'{name} ezt tanítja: {random.choice(tantárgyak)}')
