def keretez(szoveg:str) -> str:
    vonal:str = '+' + '-' * (len(szoveg) + 2) + '+'
    return f'{vonal}\n| {szoveg} |\n{vonal}'
