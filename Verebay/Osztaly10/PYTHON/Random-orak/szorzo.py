import math
from math import radians

mekkora:int = int(input('Mekkora legyen a háromszög: '))
soros:str

for sor in range(1, mekkora + 1):
    soros = ''
    for oszlop in range(1, sor + 1):
        soros += f'{sor * oszlop:>4}'
    print(soros)
