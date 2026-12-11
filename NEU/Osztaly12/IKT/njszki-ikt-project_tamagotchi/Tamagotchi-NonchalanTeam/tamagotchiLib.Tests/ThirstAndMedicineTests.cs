using Microsoft.VisualStudio.TestTools.UnitTesting;
using tamagotchiLib;

namespace tamagotchiLib.Tests
{
    [TestClass]
    public class ThirstAndMedicineTests
    {
        private Pet _pet = null!;

        [TestInitialize]
        public void Setup()
        {
            _pet = new CsongorPet();
        }

        [TestMethod]
        public void Thirst_StartsAtHundred()
        {
            Assert.AreEqual(100, _pet.Thirst);
        }

        [TestMethod]
        public void UpdateState_DecreasesThirst()
        {
            _pet.UpdateState();

            Assert.AreEqual(100 - _pet.ThirstDecreaseRate, _pet.Thirst);
        }

        [TestMethod]
        public void Sickness_DoublesThirstDecay()
        {
            _pet.IsSick = true;

            _pet.UpdateState();

            Assert.AreEqual(100 - _pet.ThirstDecreaseRate * 2, _pet.Thirst);
        }

        [TestMethod]
        public void Drink_IncreasesThirst()
        {
            for (int i = 0; i < 30; i++) _pet.UpdateState();
            int before = _pet.Thirst;

            _pet.Drink();

            Assert.AreEqual(before + 25, _pet.Thirst);
        }

        [TestMethod]
        public void Drink_CapsThirstAtHundred()
        {
            _pet.Drink();
            _pet.Drink();

            Assert.AreEqual(100, _pet.Thirst);
        }

        [TestMethod]
        public void Drink_DoesNothingIfDead()
        {
            _pet.ApplyTimeElapsed(TimeSpan.FromMinutes(5));
            int before = _pet.Thirst;

            _pet.Drink();

            Assert.AreEqual(before, _pet.Thirst);
        }

        [TestMethod]
        public void ZeroThirst_DecreasesHealth_EvenWhenFed()
        {
            for (int i = 0; i < 100; i++)
            {
                _pet.UpdateState();
                _pet.Feed();
            }
            Assert.AreEqual(0, _pet.Thirst);
            int before = _pet.Health;

            _pet.UpdateState();
            _pet.Feed();

            Assert.AreEqual(before - 5, _pet.Health);
        }

        [TestMethod]
        public void NeverDrinking_KillsThePet()
        {
            for (int i = 0; i < 130 && _pet.IsAlive; i++)
            {
                _pet.UpdateState();
                _pet.Feed();
            }

            Assert.IsFalse(_pet.IsAlive);
            Assert.IsFalse(_pet.DiedWithPride);
        }

        [TestMethod]
        public void DrinkingAndEating_KeepsPetAlive()
        {
            for (int i = 0; i < 200; i++)
            {
                _pet.UpdateState();
                if (_pet.Hunger < 50) _pet.Feed();
                if (_pet.Thirst < 50) _pet.Drink();
            }

            Assert.IsTrue(_pet.IsAlive);
            Assert.AreEqual(100, _pet.Health);
        }

        [TestMethod]
        public void ApplyTimeElapsed_DecreasesThirst()
        {
            _pet.ApplyTimeElapsed(TimeSpan.FromSeconds(30));

            Assert.AreEqual(100 - 30 * _pet.ThirstDecreaseRate, _pet.Thirst);
        }

        [TestMethod]
        public void ApplyTimeElapsed_ThirstAtZero_DamagesHealth()
        {
            Pet david = new DavidPet();
            for (int i = 0; i < 2; i++) david.Feed();

            // David loses 3 thirst per second: 100 / 3 = 33 seconds to reach 0.
            david.ApplyTimeElapsed(TimeSpan.FromSeconds(35));

            Assert.AreEqual(0, david.Thirst);
            Assert.IsTrue(david.Health < 100);
        }

        [TestMethod]
        public void BecomingSick_SetsSeverityBetweenOneAndThree()
        {
            _pet.IsSick = true;

            Assert.IsTrue(_pet.SicknessSeverity >= 1 && _pet.SicknessSeverity <= Pet.MaxMedicineDose);
            Assert.AreNotEqual("none", _pet.SicknessLevel);
        }

        [TestMethod]
        public void HealthyPet_HasNoSeverity()
        {
            Assert.AreEqual(0, _pet.SicknessSeverity);
            Assert.AreEqual("none", _pet.SicknessLevel);
        }

        [TestMethod]
        public void GiveMedicine_CorrectDose_CuresPet()
        {
            _pet.IsSick = true;
            int dose = _pet.SicknessSeverity;

            var result = _pet.GiveMedicine(dose);

            Assert.AreEqual(MedicineResult.Cured, result);
            Assert.IsFalse(_pet.IsSick);
            Assert.IsTrue(_pet.IsAlive);
            Assert.AreEqual(0, _pet.SicknessSeverity);
        }

        [TestMethod]
        public void GiveMedicine_CorrectDose_RestoresHealth()
        {
            for (int i = 0; i < 110; i++) { _pet.UpdateState(); _pet.Drink(); }
            _pet.IsSick = true;
            int before = _pet.Health;

            _pet.GiveMedicine(_pet.SicknessSeverity);

            Assert.AreEqual(Math.Min(100, before + 30), _pet.Health);
        }

        [TestMethod]
        public void GiveMedicine_TooMuch_KillsPet()
        {
            _pet.IsSick = true;
            _pet.SicknessSeverity = 1;

            var result = _pet.GiveMedicine(3);

            Assert.AreEqual(MedicineResult.Overdose, result);
            Assert.IsFalse(_pet.IsAlive);
            Assert.AreEqual(0, _pet.Health);
        }

        [TestMethod]
        public void GiveMedicine_TooLittle_KillsPet()
        {
            _pet.IsSick = true;
            _pet.SicknessSeverity = 3;

            var result = _pet.GiveMedicine(1);

            Assert.AreEqual(MedicineResult.Underdose, result);
            Assert.IsFalse(_pet.IsAlive);
        }

        [TestMethod]
        public void GiveMedicine_WrongDose_RaisesPetDied()
        {
            bool died = false;
            _pet.PetDied += () => died = true;
            _pet.IsSick = true;
            _pet.SicknessSeverity = 2;

            _pet.GiveMedicine(1);

            Assert.IsTrue(died);
        }

        [TestMethod]
        public void GiveMedicine_HealthyPet_DoesNothing()
        {
            var result = _pet.GiveMedicine(3);

            Assert.AreEqual(MedicineResult.NotSick, result);
            Assert.IsTrue(_pet.IsAlive);
            Assert.AreEqual(100, _pet.Health);
        }

        [TestMethod]
        public void GiveMedicine_DeadPet_ReturnsDead()
        {
            _pet.ApplyTimeElapsed(TimeSpan.FromMinutes(5));

            Assert.AreEqual(MedicineResult.Dead, _pet.GiveMedicine(1));
        }

        [TestMethod]
        public void SaveData_KeepsThirstAndSeverity()
        {
            _pet.Name = "Teszt";
            for (int i = 0; i < 10; i++) _pet.UpdateState();
            _pet.IsSick = true;
            _pet.SicknessSeverity = 2;

            var data = PetSaveData.FromPet(_pet);
            data.LastSaved = DateTime.Now;
            var loaded = data.ToPet();

            Assert.IsTrue(Math.Abs(_pet.Thirst - loaded.Thirst) <= 2);
            Assert.IsTrue(loaded.IsSick);
            Assert.AreEqual(2, loaded.SicknessSeverity);
        }

        [TestMethod]
        public void SaveData_OldSaveWithoutThirst_StartsHydrated()
        {
            var json = "{\"Name\":\"Old\",\"PetType\":\"Csongor\",\"Hunger\":80,\"Happiness\":80,\"Health\":100,\"IsAlive\":true,\"LastSaved\":\"" + DateTime.Now.ToString("o") + "\"}";
            var data = System.Text.Json.JsonSerializer.Deserialize<PetSaveData>(json)!;

            var pet = data.ToPet();

            Assert.IsTrue(pet.Thirst >= 98);
            Assert.IsTrue(pet.IsAlive);
        }
    }
}
