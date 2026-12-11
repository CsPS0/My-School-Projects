import random

#list = [1, 2, 3, 4, 5, 6, 7, 8, 9]
n:int = random.randint(1, 22)
m:int = random.randint(1, 22)
eredmeny:int = int(input(f'{n} + {m} = ? ird be a megoldásnak az eredményét: '))

if eredmeny == n + m:
    print('Helyes!')
else:
    print(f'Nem jó, a helyes eredmény: {n + m}')
