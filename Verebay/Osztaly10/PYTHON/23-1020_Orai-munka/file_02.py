x:int = int(input('Adj meg egy számot: '))
y:int = int(input('Adj meg még egy számot: '))
muvelet:str = input('Milyen műveletet végezzek? (+, -, *, /): ')

if muvelet == '+':
    print(x+y)
elif muvelet == '-':
    print(x-y)
elif muvelet == '*':
    print(x*y)
elif muvelet == '/':
    if y == 0: print('Nullával nem lehet osztani!')
    else: print(x/y)
else:
    print('Ismeretlen művelet!')
