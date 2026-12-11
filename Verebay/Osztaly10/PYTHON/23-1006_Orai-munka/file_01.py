from math import pi

r:float = float(input('Add meg a kör sugarát(cm): '))
haromszog:float = float(input('Add meg a háromszög oldlának hosszúságát(cm): '))
K:float = 2*r*pi
H:float = 3*haromszog

print(f'A kör kerülete: {K:.2f} cm')
print(f'A háromszög kerülete: {H:.2f} cm')
if K == H:
    print('A két kerület egyenlő')
elif K > H:
    print('A kör kerülete a nagyobb')
else:
    print('A háromszög kerülete a nagyobb')
