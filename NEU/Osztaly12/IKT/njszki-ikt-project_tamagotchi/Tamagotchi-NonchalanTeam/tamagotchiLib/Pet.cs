using System;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace tamagotchiLib
{
    public enum MedicineResult
    {
        NotSick,
        Cured,
        Overdose,
        Underdose,
        Dead,
    }

    public abstract class Pet : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private string _name = string.Empty;
        private int _hunger = 100;
        private int _thirst = 100;
        private int _sicknessSeverity = 0;
        private int _happiness = 100;
        private int _health = 100;
        private int _age = 0;
        private bool _isAlive = true;
        private bool _isSick = false;
        private TimeSpan _survivalTime = TimeSpan.Zero;
        private bool _diedWithPride = false;

        public TimeSpan SurvivalTime
        {
            get => _survivalTime;
            set
            {
                if (_survivalTime != value)
                {
                    _survivalTime = value;
                    OnPropertyChanged(nameof(SurvivalTime));
                }
            }
        }

        public bool DiedWithPride
        {
            get => _diedWithPride;
            set
            {
                if (_diedWithPride != value)
                {
                    _diedWithPride = value;
                    OnPropertyChanged(nameof(DiedWithPride));
                }
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged(nameof(Name));
                }
            }
        }

        public int Hunger
        {
            get => _hunger;
            internal set
            {
                if (_hunger != value)
                {
                    _hunger = value;
                    OnPropertyChanged(nameof(Hunger));
                }
            }
        }

        public int Thirst
        {
            get => _thirst;
            internal set
            {
                if (_thirst != value)
                {
                    _thirst = value;
                    OnPropertyChanged(nameof(Thirst));
                }
            }
        }

        // 0 = healthy, 1 = mild, 2 = serious, 3 = severe.
        // The correct medicine dose (number of pills) equals the severity.
        public int SicknessSeverity
        {
            get => _sicknessSeverity;
            internal set
            {
                if (_sicknessSeverity != value)
                {
                    _sicknessSeverity = value;
                    OnPropertyChanged(nameof(SicknessSeverity));
                    OnPropertyChanged(nameof(SicknessLevel));
                }
            }
        }

        public string SicknessLevel => SicknessSeverity switch
        {
            1 => "mild",
            2 => "serious",
            3 => "severe",
            _ => "none",
        };

        public int Happiness
        {
            get => _happiness;
            internal set
            {
                if (_happiness != value)
                {
                    _happiness = value;
                    OnPropertyChanged(nameof(Happiness));
                }
            }
        }







        public int Health
        {
            get => _health;
            internal set
            {
                if (_health != value)
                {
                    _health = value;
                    OnPropertyChanged(nameof(Health));
                }
            }
        }

        public int Age
        {
            get => _age;
            internal set
            {
                if (_age != value)
                {
                    _age = value;
                    OnPropertyChanged(nameof(Age));
                }
            }
        }

        public bool IsAlive
        {
            get => _isAlive;
            set
            {
                if (_isAlive != value)
                {
                    _isAlive = value;
                    OnPropertyChanged(nameof(IsAlive));
                }
            }
        }

        public bool IsSick
        {
            get => _isSick;
            set
            {
                if (_isSick != value)
                {
                    _isSick = value;
                    SicknessSeverity = value ? _random.Next(1, MaxMedicineDose + 1) : 0;
                    OnPropertyChanged(nameof(IsSick));
                }
            }
        }

        private int _money = 300;
        public int Money
        {
            get => _money;
            set
            {
                if (_money != value)
                {
                    _money = value;
                    OnPropertyChanged(nameof(Money));
                }
            }
        }

        private int _foodStock = 5;
        public int FoodStock
        {
            get => _foodStock;
            set
            {
                if (_foodStock != value)
                {
                    _foodStock = value;
                    OnPropertyChanged(nameof(FoodStock));
                }
            }
        }

        private int _snakeHighScore = 0;
        public int SnakeHighScore
        {
            get => _snakeHighScore;
            set
            {
                if (_snakeHighScore != value)
                {
                    _snakeHighScore = value;
                    OnPropertyChanged(nameof(SnakeHighScore));
                }
            }
        }
        
        public string? CurrentHat { get; protected set; }
        public string? CurrentShirt { get; protected set; }
        public string? CurrentPants { get; protected set; }
        public ObservableCollection<string> OwnedClothes { get; } = new();

        public abstract bool CanWearClothes { get; }
        public abstract string PetType { get; }

        public bool IsTutorialActive { get; set; } = false;
        public int TutorialStep { get; set; } = 0;

        public int HungerDecreaseRate { get; set; } = 2;
        public int HappinessDecreaseRate { get; set; } = 1;
        public int ThirstDecreaseRate { get; set; } = 2;
        public const int MaxMedicineDose = 3;
        protected bool CanGetSickRandomly { get; set; } = true;

        private int _ageUpdateCounter = 0;
        private const int AgeThreshold = 10; 
        private const int UpdatesPerAge = 60; 

        public event Action? PetDied;

        public void Feed()
        {
            if (!IsAlive) return;
            Hunger = Math.Min(100, Hunger + 20);
        }

        public void Drink()
        {
            if (!IsAlive) return;
            Thirst = Math.Min(100, Thirst + 25);
        }

        // Gives the pet the given number of pills. Only the dose that matches the
        // sickness severity cures it; any other dose kills a sick pet.
        public MedicineResult GiveMedicine(int dose)
        {
            if (!IsAlive) return MedicineResult.Dead;
            if (!IsSick) return MedicineResult.NotSick;

            if (dose == SicknessSeverity)
            {
                IsSick = false;
                Health = Math.Min(100, Health + 30);
                return MedicineResult.Cured;
            }

            Health = 0;
            Die(false);
            return dose > SicknessSeverity ? MedicineResult.Overdose : MedicineResult.Underdose;
        }

        // Treatment with the correct dose (used by tests and save helpers).
        public void Heal()
        {
            if (!IsAlive) return;
            Health = Math.Min(100, Health + 30);
            IsSick = false;
        }

        public void IncreaseHappiness(int amount)
        {
            if (!IsAlive) return;
            Happiness = Math.Clamp(Happiness + amount, 0, 100);
        }

        
        
        
        
        
        public string Interact()
        {
            if (!IsAlive) return "Pet is no longer with us...";

            string actionName;
            int happinessBoost;

            if (Age < AgeThreshold)
            {
                
                actionName = "Play";
                happinessBoost = 15;
            }
            else
            {
                
                actionName = "Party";
                happinessBoost = 25; 
            }

            IncreaseHappiness(happinessBoost);
            return actionName;
        }

        private static readonly Random _random = new();

        public virtual void UpdateState()
        {
            if (!IsAlive) return;

            SurvivalTime = SurvivalTime.Add(TimeSpan.FromSeconds(1));
            if (SurvivalTime.TotalMinutes >= 5)
            {
                Die(true);
                return;
            }

            _ageUpdateCounter++;
            if (_ageUpdateCounter >= UpdatesPerAge)
            {
                Age++;
                _ageUpdateCounter = 0;
            }

            if (CanGetSickRandomly && !IsSick && _random.Next(0, 500) == 0)
            {
                IsSick = true;
            }

            int hungerDecay = IsSick ? HungerDecreaseRate * 2 : HungerDecreaseRate;
            int thirstDecay = IsSick ? ThirstDecreaseRate * 2 : ThirstDecreaseRate;
            int happinessDecay = IsSick ? HappinessDecreaseRate * 2 : HappinessDecreaseRate;

            Hunger = Math.Max(0, Hunger - hungerDecay);
            Thirst = Math.Max(0, Thirst - thirstDecay);
            IncreaseHappiness(-(happinessDecay));

            if (Hunger == 0)
            {
                Health = Math.Max(0, Health - 5);
            }

            if (Thirst == 0)
            {
                Health = Math.Max(0, Health - 5);
            }

            if (Health <= 0)
            {
                Die(false);
            }
        }

        public void ApplyTimeElapsed(TimeSpan elapsed)
        {
            if (!IsAlive) return;

            SurvivalTime = SurvivalTime.Add(elapsed);
            if (SurvivalTime.TotalMinutes >= 5)
            {
                SurvivalTime = TimeSpan.FromMinutes(5);
                Die(true);
                return;
            }

            int updates = (int)elapsed.TotalSeconds;
            if (updates <= 0) return;

            int hungerDecay = IsSick ? HungerDecreaseRate * 2 : HungerDecreaseRate;
            int thirstDecay = IsSick ? ThirstDecreaseRate * 2 : ThirstDecreaseRate;
            int happinessDecay = IsSick ? HappinessDecreaseRate * 2 : HappinessDecreaseRate;

            int oldHunger = Hunger;
            int oldThirst = Thirst;

            Hunger = Math.Max(0, Hunger - (updates * hungerDecay));
            Thirst = Math.Max(0, Thirst - (updates * thirstDecay));
            Happiness = Math.Max(0, Happiness - (updates * happinessDecay));

            if (Hunger == 0)
            {
                int hungerSecondsToZero = hungerDecay > 0 ? (oldHunger / hungerDecay) : int.MaxValue;
                int healthDecaySeconds = Math.Max(0, updates - hungerSecondsToZero);
                
                Health = Math.Max(0, Health - (healthDecaySeconds * 5));
            }

            if (Thirst == 0)
            {
                int thirstSecondsToZero = thirstDecay > 0 ? (oldThirst / thirstDecay) : int.MaxValue;
                int healthDecaySeconds = Math.Max(0, updates - thirstSecondsToZero);

                Health = Math.Max(0, Health - (healthDecaySeconds * 5));
            }

            if (Health <= 0)
            {
                Die(false);
            }
        }

        protected void Die(bool withPride)
        {
            IsAlive = false;
            DiedWithPride = withPride;
            PetDied?.Invoke();
        }

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public virtual void Equip(string itemType, string? itemId)
        {
            if (!CanWearClothes) return;

            switch (itemType.ToLower())
            {
                case "hat":
                    CurrentHat = itemId;
                    OnPropertyChanged(nameof(CurrentHat));
                    break;
                case "shirt":
                    CurrentShirt = itemId;
                    OnPropertyChanged(nameof(CurrentShirt));
                    break;
                case "pants":
                    CurrentPants = itemId;
                    OnPropertyChanged(nameof(CurrentPants));
                    break;
            }
        }
    }

    public class CsongorPet : Pet
    {
        public override bool CanWearClothes => true;
        public override string PetType => "Csongor";

        public CsongorPet()
        {
            HungerDecreaseRate = 1;
            ThirstDecreaseRate = 1;
            HappinessDecreaseRate = 1;
            CanGetSickRandomly = false;
            Money = 300;
            IsTutorialActive = true;
            TutorialStep = 0;
        }
    }

    public class DavidPet : Pet
    {
        public override bool CanWearClothes => false;
        public override string PetType => "Dávid";

        public DavidPet()
        {
            HungerDecreaseRate = 4;
            ThirstDecreaseRate = 3;
            HappinessDecreaseRate = 3;
            IsTutorialActive = false;
        }
    }
}

