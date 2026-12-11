# Tesztelési jegyzőkönyv

- **Dátum:** 2026-12-11
- **Környezet:** Windows 11, .NET SDK 11.0.101, cél keretrendszer net10.0, MSTest 3.1.1
- **Parancs:** `dotnet test tamagotchiLib.Tests/tamagotchiLib.Tests.csproj`
- **Terv:** [Tesztelesi-terv.md](Tesztelesi-terv.md)

## Összesítés

| Tesztosztály | Tesztek | Sikeres | Sikertelen |
|---|---|---|---|
| `PetTests` | 27 | 27 | 0 |
| `PetSaveLoadTests` | 17 | 17 | 0 |
| `ThirstAndMedicineTests` | 22 | 22 | 0 |
| **Összesen** | **66** | **66** | **0** |

A tesztkészletet háromszor egymás után lefuttattuk, mindhárom futás 66/66 sikeres volt (futásidő kb. 150 ms). A véletlen betegséget használó tesztek sem adtak eltérő eredményt.

## Tesztesetek lefedése

| Terv # | Teszt(ek) | Eredmény |
|---|---|---|
| 1 | `Constructor_InitializesWithDefaultValues`, `Thirst_StartsAtHundred` | Sikeres |
| 2 | `Feed_IncreasesHunger`, `Feed_CapsHungerAt100` | Sikeres |
| 3 | `Drink_IncreasesThirst`, `Drink_CapsThirstAtHundred` | Sikeres |
| 4 | `UpdateState_DecreasesResources`, `UpdateState_DecreasesThirst` | Sikeres |
| 5 | `Sickness_DoublesThirstDecay` | Sikeres |
| 6 | `UpdateState_DecreasesHealthWhenResourcesLow`, `Die_SetsIsAliveToFalse`, `PetDied_EventIsRaised` | Sikeres |
| 7 | `ZeroThirst_DecreasesHealth_EvenWhenFed`, `NeverDrinking_KillsThePet` | Sikeres |
| 8 | `DrinkingAndEating_KeepsPetAlive` | Sikeres |
| 9 | `BecomingSick_SetsSeverityBetweenOneAndThree`, `HealthyPet_HasNoSeverity` | Sikeres |
| 10 | `GiveMedicine_CorrectDose_CuresPet`, `GiveMedicine_CorrectDose_RestoresHealth` | Sikeres |
| 11 | `GiveMedicine_TooMuch_KillsPet`, `GiveMedicine_WrongDose_RaisesPetDied` | Sikeres |
| 12 | `GiveMedicine_TooLittle_KillsPet` | Sikeres |
| 13 | `GiveMedicine_HealthyPet_DoesNothing` | Sikeres |
| 14 | `Feed_DoesNothingIfDead`, `Heal_DoesNothingIfDead`, `Drink_DoesNothingIfDead`, `GiveMedicine_DeadPet_ReturnsDead`, `UpdateState_DoesNothingIfDead` | Sikeres |
| 15 | `Age_*`, `Interact_*` | Sikeres |
| 16 | `Pet_DiesAtFiveMinutes` | Sikeres |
| 17 | `CsongorPet_UpdateState_DoesNotRandomlySetSickness`, `DavidPet_UpdateState_CanRandomlySetSickness` | Sikeres |
| 18 | `SavePet_CreatesJsonFile`, `SavePet_ContainsCorrectData` | Sikeres |
| 19 | `LoadPet_ReturnsCorrectPet`, `SaveAndLoadPet_PreservesState`, `PetSaveData_*`, `SaveData_KeepsThirstAndSeverity` | Sikeres |
| 20 | `SaveData_OldSaveWithoutThirst_StartsHydrated` | Sikeres |
| 21 | `Pet_DiesAtFiveMinutes`, `ApplyTimeElapsed_DecreasesThirst`, `ApplyTimeElapsed_ThirstAtZero_DamagesHealth` | Sikeres |
| 22 | `SavePet_ThrowsExceptionForEmptyPath`, `SavePet_ThrowsExceptionForNullPet`, `LoadPet_ThrowsExceptionWhenFileNotFound`, `LoadPet_ThrowsExceptionForCorruptedJson`, `SaveFileExists_*`, `DeleteSaveFile_RemovesFile`, `LoadShopItems_ReturnsItems` | Sikeres |

## Talált hibák és javítások
1. **A szomjúság hiányzott.** A `SavePet_ContainsCorrectData` teszt kifejezetten azt ellenőrizte, hogy a mentésben nincs `Thirst`. A szomjúság bevezetése után a teszt elvárását megfordítottuk.
2. **Az éhezést vizsgáló tesztek a szomjúság miatt hamarabb halt kisállattal futottak.** A szomjúság bevezetése után három teszt (`Heal_IncreasesHealth`, `UpdateState_DecreasesHealthWhenResourcesLow`, `Health_CanBeDecreasedCorrectly`) elbukott, mert 110 tikk alatt a kisállat szomjan is halt. Ezekben a tesztekben a kisállatot minden tikkben megitatjuk, így újra csak az éhség hatását mérik.
3. **A régi mentések szomjúság nélkül 0-s értékkel töltődtek volna be.** A `PetSaveData.Thirst` alapértéke 100 lett; a `SaveData_OldSaveWithoutThirst_StartsHydrated` teszt ezt ellenőrzi.
4. **A felnőtt kisállat tesztjei valójában nem ellenőriztek semmit.** Az `Interact_GrownPet_ReturnsPartyAction` és az `Interact_GrownPet_IncreasesHappinessByTwentyFive` 1000 tikket futtatott, de a kisállat 300 tikknél (5 perc, 4 éves korban) meghal, így az `if (Age >= 10)` feltételben lévő ellenőrzés sosem futott le. A tesztek most közvetlenül 10-re állítják a kort, és valóban ellenőrzik a "Party" akciót és a +25 boldogságot.

## Ismert korlátok (nem javítva)
- **A "Party" akció a valódi játékban elérhetetlen:** a kisállat 5 perc után meghal, ekkor a kora 4, a "Party" pedig 10-es kortól jár.
- **Nehezebb túlélés:** a HEAL gomb helyett gyógyszer van, így egészséget csak beteg kisállat helyes adaggal kaphat vissza. A szomjúság egy második, tikkenként 5 pontos egészségvesztést jelent. Dávid (éhség −4/s, 5 kezdő étel) Snake-ből szerzett étel nélkül kb. 70 másodperc alatt elpusztul.

## Kézi ellenőrzés
A felület kézi tesztje ebben a körben nem történt meg; a `dotnet build` hibátlan (0 figyelmeztetés, 0 hiba). A terv "Kézi ellenőrzés" lépéseit a bemutató előtt el kell végezni.
