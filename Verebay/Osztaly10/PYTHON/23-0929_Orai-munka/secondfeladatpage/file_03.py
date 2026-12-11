from math import sqrt

a:float = float(input('Add meg a Háromszögnek az A oldalát: '))
b:float = float(input('Add meg a Háromszögnek az B oldalát: '))
c:float = float(input('Add meg a Háromszögnek az C oldalát: '))
T:float = 0
K:float = 0

if a + b > c and a + c > b and b + c > a:
    K = a + b + c
    s:float = K / 2
    T = sqrt(s*(s-a)*(s-b)*(s-c))
    print(f'Terület: {T}')
    print(f'Kerület: {K}')
else:
    print('Ilyen háromszög nem létezik!')
