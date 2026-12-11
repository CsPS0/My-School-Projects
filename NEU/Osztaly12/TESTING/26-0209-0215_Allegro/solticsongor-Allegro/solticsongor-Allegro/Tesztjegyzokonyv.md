# Tesztjegyzőkönyv – allegro.hu (MSTest + Selenium)

- Tesztelt rendszer: https://allegro.hu
- Eszközök: .NET 10, MSTest 3.8.2, Selenium.WebDriver 4.40.0, ChromeDriver (Brave böngésző, ha telepítve van)
- Tesztosztály: `AllegroTests` (`AllegroTests.cs`)
- Futtatás: `dotnet test` vagy a `Program.cs` futtatója (1-es mód: C# tesztek, a CAPTCHA-t kézzel kell megoldani)

## Tesztesetek

| # | Teszt metódus | Feladatpont | Lépések | Elvárt eredmény | Eredmény |
| :--- | :--- | :--- | :--- | :--- | :--- |
| 1 | `Test1_ProductToCart` | Termék kosárba helyezése | Keresés: „lego” → első termék megnyitása → „Kosárba” gomb | A kosár oldal vagy a kosár visszajelzés megjelenik | |
| 2 | `Test2_NavigationLogo` | Navigációs elem | Keresés: „iphone” → kattintás az Allegro logóra | Az URL megváltozik, a főoldal (allegro.hu) töltődik be | |
| 3 | `Test3_SearchInputField` | Beviteli mező | „laptop” beírása a keresőmezőbe | A mező értéke pontosan „laptop” | |
| 4 | `Test4_SearchButton` | Gomb működése | „samsung” beírása → kattintás a keresés gombra | A találati oldal URL-je tartalmazza: „samsung” | |
| 5 | `Test5_InvalidLoginError` | Hibás bejelentkezés | /bejelentkezes → nem létező e-mail és hibás jelszó → Belépés | Hibaüzenet jelenik meg, a felhasználó a bejelentkezési oldalon marad | |

Az „Eredmény” oszlopot a `dotnet test` futás után kell kitölteni (Sikeres / Sikertelen, hiba esetén a hibaüzenettel).

## Futtatási napló (a `Program.cs` futtató írja)

| Timestamp | Mode | Status |
| :--- | :--- | :--- |
| 2026-02-14 10:47:45 | Illegal (Python) | ✅ PASSED |
| 2026-02-14 10:49:31 | Illegal (Python) | ❌ FAILED |
