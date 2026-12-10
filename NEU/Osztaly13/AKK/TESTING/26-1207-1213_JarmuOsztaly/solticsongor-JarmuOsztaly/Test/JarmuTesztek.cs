using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace Test;

public class JarmuTesztek
{
    private IWebDriver Driver = null!;

    [SetUp]
    public void Setup()
    {
        const string brave = @"C:\Program Files\BraveSoftware\Brave-Browser\Application\brave.exe";
        Assert.That(File.Exists(brave), Is.True, $"A tesztekhez Brave böngésző kell, de nem található: {brave}");

        var options = new ChromeOptions { BinaryLocation = brave };
        options.AddArgument("--start-maximized");

        Driver = new ChromeDriver(options);
        Driver.Navigate().GoToUrl(new Uri(Path.Combine(AppContext.BaseDirectory, "oldal", "fooldal.html")).AbsoluteUri);
    }

    [TearDown]
    public void TearDown()
    {
        Driver?.Quit();
        Driver?.Dispose();
    }

    private string Szoveg(string id)
    {
        return Driver.FindElement(By.Id(id)).Text;
    }

    private void Kattint(string onclick, string? valasz = null)
    {
        Driver.FindElement(By.CssSelector($"button[onclick='{onclick}']")).Click();
        if (valasz != null)
        {
            var prompt = Driver.SwitchTo().Alert();
            prompt.SendKeys(valasz);
            prompt.Accept();
        }
    }

    private string Felugro()
    {
        var alert = Driver.SwitchTo().Alert();
        var szoveg = alert.Text ?? "";
        alert.Accept();
        return szoveg;
    }

    [Test]
    public void Oldal_CimEsNyelv()
    {
        Assert.That(Driver.Title, Is.EqualTo("Jármű osztály projekt"), "Az oldal címe nem megfelelő!");
        Assert.That(Driver.FindElement(By.TagName("html")).GetAttribute("lang"), Is.EqualTo("hu"), "Az oldal nyelve nem magyar!");
        Assert.That(Driver.FindElements(By.TagName("h1")).Select(h => h.Text), Is.EqualTo(new[] { "Motor", "Kamion" }), "A főcímek nem megfelelőek!");
    }

    [Test]
    public void Motor_KezdoAllapot()
    {
        Assert.That(Szoveg("motorJelenlegiUzemanyag"), Is.EqualTo("Jelenlegi üzemanyag szint: 70%"), "A motor kezdő üzemanyag szintje nem megfelelő!");
        Assert.That(Szoveg("motorJelenlegiSebesseg"), Is.EqualTo("Jelenlegi sebesség: 120 km/h"), "A motor kezdő sebessége nem megfelelő!");
        Assert.That(Szoveg("motorHibaUzenet"), Is.Empty, "Kezdetben nem lehet hibaüzenet!");
        Assert.That(Szoveg("motorSikerUzenet"), Is.Empty, "Kezdetben nem lehet sikerüzenet!");
    }

    [Test]
    public void Motor_Gyorsitas_NoveliASebessegetEsFogyasztUzemanyagot()
    {
        Kattint("motor.gyorsitas()", "30");

        Assert.That(Szoveg("motorJelenlegiSebesseg"), Is.EqualTo("Jelenlegi sebesség: 150 km/h"), "A gyorsítás után nem nőtt meg megfelelően a sebesség!");
        Assert.That(Szoveg("motorJelenlegiUzemanyag"), Is.EqualTo("Jelenlegi üzemanyag szint: 66%"), "A gyorsítás után nem csökkent megfelelően az üzemanyag!");
    }

    [Test]
    public void Motor_Gyorsitas_VegsebessegFolott_HibaUzenet()
    {
        Kattint("motor.gyorsitas()", "200");

        Assert.That(Szoveg("motorHibaUzenet"), Is.EqualTo("A végsebesség 300 km/h, nem lehet ennyit gyorsítani!"), "A végsebesség túllépésénél nem jelent meg a hibaüzenet!");
        Assert.That(Szoveg("motorJelenlegiSebesseg"), Is.EqualTo("Jelenlegi sebesség: 120 km/h"), "Hibás gyorsításnál nem változhat a sebesség!");
    }

    [TestCase("abc")]
    [TestCase("0")]
    [TestCase("-5")]
    [TestCase("300")]
    public void Motor_Gyorsitas_HibasErtek_Figyelmeztetes(string ertek)
    {
        Kattint("motor.gyorsitas()", ertek);

        Assert.That(Felugro(), Is.EqualTo("Hibás vagy üres paramétert adtál meg!"), $"Hibás értéknél ({ertek}) nem jelent meg a figyelmeztetés!");
        Assert.That(Szoveg("motorJelenlegiSebesseg"), Is.EqualTo("Jelenlegi sebesség: 120 km/h"), "Hibás értéknél nem változhat a sebesség!");
    }

    [Test]
    public void Motor_Lassitas_CsokkentiASebesseget()
    {
        Kattint("motor.lassitas()", "20");

        Assert.That(Szoveg("motorJelenlegiSebesseg"), Is.EqualTo("Jelenlegi sebesség: 100 km/h"), "A lassítás után nem csökkent megfelelően a sebesség!");
        Assert.That(Szoveg("motorJelenlegiUzemanyag"), Is.EqualTo("Jelenlegi üzemanyag szint: 69%"), "A lassítás után nem csökkent megfelelően az üzemanyag!");
    }

    [Test]
    public void Motor_Lassitas_NullaAla_HibaUzenet()
    {
        Kattint("motor.lassitas()", "130");

        Assert.That(Szoveg("motorHibaUzenet"), Is.EqualTo("A minimum sebesség 0 km/h, nem lehet ennyit lassítani!"), "A 0 km/h alá lassításnál nem jelent meg a hibaüzenet!");
        Assert.That(Szoveg("motorJelenlegiSebesseg"), Is.EqualTo("Jelenlegi sebesség: 120 km/h"), "Hibás lassításnál nem változhat a sebesség!");
    }

    [Test]
    public void Motor_Egykerekezes_Sikeres()
    {
        Kattint("motor.egykerekezes()");

        Assert.That(Szoveg("motorSikerUzenet"), Is.EqualTo("Sikeres egykerekezés!"), "120 km/h-nál sikeresnek kellene lennie az egykerekezésnek!");
    }

    [Test]
    public void Motor_Egykerekezes_AlacsonySebessegnel_Sikertelen()
    {
        Kattint("motor.lassitas()", "70");
        Kattint("motor.egykerekezes()");

        Assert.That(Szoveg("motorHibaUzenet"), Is.EqualTo("Sikertelen egykerekezés! Túl alacsony a sebesség!"), "50 km/h-nál sikertelennek kellene lennie az egykerekezésnek!");
    }

    [Test]
    public void Motor_UresTankkal_TankolniKell_MajdTankolasUtanTele()
    {
        Kattint("motor.gyorsitas()", "180");
        Kattint("motor.lassitas()", "290");
        Kattint("motor.gyorsitas()", "290");
        Kattint("motor.lassitas()", "10");

        Assert.That(Szoveg("motorHibaUzenet"), Is.EqualTo("Tankolnod kell mielőtt bármi mást csinálhatsz!"), "Üres tanknál nem jelent meg a tankolási hibaüzenet!");

        Kattint("motor.tankolas()");

        Assert.That(Szoveg("motorJelenlegiUzemanyag"), Is.EqualTo("Jelenlegi üzemanyag szint: 100%"), "Tankolás után nem lett tele a tank!");
    }

    [Test]
    public void Motor_TobbSebessegValtozas_UzemanyagCsokken()
    {
        Kattint("motor.gyorsitas()", "180");
        Kattint("motor.lassitas()", "290");
        Kattint("motor.gyorsitas()", "290");

        Assert.That(Szoveg("motorJelenlegiSebesseg"), Is.EqualTo("Jelenlegi sebesség: 300 km/h"), "A sebesség nem megfelelő a sebességváltozások után!");
        Assert.That(Szoveg("motorJelenlegiUzemanyag"), Is.EqualTo("Jelenlegi üzemanyag szint: -16%"), "Az üzemanyag szint nem megfelelő a sebességváltozások után!");
    }

    [Test]
    public void Kamion_KezdoAllapot()
    {
        Assert.That(Szoveg("kamionJelenlegiUzemanyag"), Is.EqualTo("Jelenlegi üzemanyag szint: 40%"), "A kamion kezdő üzemanyag szintje nem megfelelő!");
        Assert.That(Szoveg("kamionJelenlegiSebesseg"), Is.EqualTo("Jelenlegi sebesség: 75 km/h"), "A kamion kezdő sebessége nem megfelelő!");
        Assert.That(Szoveg("kamionJelenlegiRakomany"), Does.EndWith("3 tonna"), "A kamion kezdő rakománya nem megfelelő!");
    }

    [Test]
    public void Kamion_RakomanyFelirata()
    {
        Assert.That(Szoveg("kamionJelenlegiRakomany"), Is.EqualTo("Jelenlegi sebesség: 3 tonna"), "A rakomány felirata nem megfelelő!");
    }

    [Test]
    public void Kamion_Gyorsitas_NoveliASebesseget()
    {
        Kattint("kamion.gyorsitas()", "50");

        Assert.That(Szoveg("kamionJelenlegiSebesseg"), Is.EqualTo("Jelenlegi sebesség: 125 km/h"), "A gyorsítás után nem nőtt meg megfelelően a sebesség!");
        Assert.That(Szoveg("kamionJelenlegiUzemanyag"), Is.EqualTo("Jelenlegi üzemanyag szint: 33%"), "A gyorsítás után nem csökkent megfelelően az üzemanyag!");
    }

    [Test]
    public void Kamion_Gyorsitas_VegsebessegFolott_HibaUzenet()
    {
        Kattint("kamion.gyorsitas()", "70");

        Assert.That(Szoveg("kamionHibaUzenet"), Is.EqualTo("A végsebesség 140 km/h, nem lehet ennyit gyorsítani!"), "A végsebesség túllépésénél nem jelent meg a hibaüzenet!");
    }

    [Test]
    public void Kamion_Tankolas_Tele()
    {
        Kattint("kamion.tankolas()");

        Assert.That(Szoveg("kamionJelenlegiUzemanyag"), Is.EqualTo("Jelenlegi üzemanyag szint: 100%"), "Tankolás után nem lett tele a tank!");
    }

    [Test]
    public void Kamion_Felrakodas_MenetKozben_HibaUzenet()
    {
        Kattint("kamion.felrakodas()", "2");

        Assert.That(Szoveg("kamionHibaUzenet"), Is.EqualTo("Meg kell állnod (azaz sebességednek 0 km/h-nak lennie), ahhoz hogy felrakodj!"), "Menet közbeni felrakodásnál nem jelent meg a hibaüzenet!");
        Assert.That(Szoveg("kamionJelenlegiRakomany"), Does.EndWith("3 tonna"), "Menet közben nem változhat a rakomány!");
    }

    [Test]
    public void Kamion_Felrakodas_AlloKamionnal_Sikeres()
    {
        Kattint("kamion.lassitas()", "75");
        Kattint("kamion.felrakodas()", "5");

        Assert.That(Szoveg("kamionJelenlegiSebesseg"), Is.EqualTo("Jelenlegi sebesség: 0 km/h"), "A kamionnak meg kellett volna állnia!");
        Assert.That(Szoveg("kamionJelenlegiRakomany"), Does.EndWith("8 tonna"), "A felrakodás után nem nőtt meg megfelelően a rakomány!");
        Assert.That(Szoveg("kamionSikerUzenet"), Is.EqualTo("Sikeres felrakodás!"), "Sikeres felrakodásnál nem jelent meg a sikerüzenet!");
    }

    [Test]
    public void Kamion_Felrakodas_TeherbirasFolott_HibaUzenet()
    {
        Kattint("kamion.lassitas()", "75");
        Kattint("kamion.felrakodas()", "10");

        Assert.That(Szoveg("kamionHibaUzenet"), Is.EqualTo("A kamion maximum teherbírása 12 tonna, nem lehet ennyit felrakodni!"), "A teherbírás túllépésénél nem jelent meg a hibaüzenet!");
        Assert.That(Szoveg("kamionJelenlegiRakomany"), Does.EndWith("3 tonna"), "Hibás felrakodásnál nem változhat a rakomány!");
    }

    [Test]
    public void Kamion_Lerakodas_Sikeres()
    {
        Kattint("kamion.lassitas()", "75");
        Kattint("kamion.lerakodas()", "3");

        Assert.That(Szoveg("kamionJelenlegiRakomany"), Does.EndWith("0 tonna"), "A lerakodás után nem csökkent megfelelően a rakomány!");
        Assert.That(Szoveg("kamionSikerUzenet"), Is.EqualTo("Sikeres lerakodás!"), "Sikeres lerakodásnál nem jelent meg a sikerüzenet!");
    }

    [Test]
    public void Kamion_Lerakodas_TobbMintARakomany_HibaUzenet()
    {
        Kattint("kamion.lassitas()", "75");
        Kattint("kamion.lerakodas()", "5");

        Assert.That(Szoveg("kamionHibaUzenet"), Is.EqualTo("A rakomány nem lehet negatív mennyiségű, nem lehet ennyit lerakodni!"), "A rakománynál nagyobb lerakodásnál nem jelent meg a hibaüzenet!");
    }

    [Test]
    public void Kamion_Lerakodas_KerdesSzovege()
    {
        Kattint("kamion.lassitas()", "75");
        Kattint("kamion.lerakodas()");

        var prompt = Driver.SwitchTo().Alert();
        var szoveg = prompt.Text;
        prompt.Dismiss();
        Felugro();

        Assert.That(szoveg, Is.EqualTo("Kérlek add meg, hogy mennyit szeretnél felrakodni!"), "A lerakodás kérdése nem megfelelő!");
    }

    [TestCase("abc")]
    [TestCase("0")]
    [TestCase("-5")]
    [TestCase("300")]
    public void Motor_Lassitas_HibasErtek_Figyelmeztetes(string ertek)
    {
        Kattint("motor.lassitas()", ertek);

        Assert.That(Felugro(), Is.EqualTo("Hibás vagy üres paramétert adtál meg!"), $"Hibás értéknél ({ertek}) nem jelent meg a figyelmeztetés!");
        Assert.That(Szoveg("motorJelenlegiSebesseg"), Is.EqualTo("Jelenlegi sebesség: 120 km/h"), "Hibás értéknél nem változhat a sebesség!");
        Assert.That(Szoveg("motorJelenlegiUzemanyag"), Is.EqualTo("Jelenlegi üzemanyag szint: 70%"), "Hibás értéknél nem változhat az üzemanyag!");
    }

    [Test]
    public void Kamion_Lassitas_CsokkentiASebesseget()
    {
        Kattint("kamion.lassitas()", "25");

        Assert.That(Szoveg("kamionJelenlegiSebesseg"), Is.EqualTo("Jelenlegi sebesség: 50 km/h"), "A lassítás után nem csökkent megfelelően a sebesség!");
        Assert.That(Szoveg("kamionJelenlegiUzemanyag"), Is.EqualTo("Jelenlegi üzemanyag szint: 38%"), "A lassítás után nem csökkent megfelelően az üzemanyag!");
    }

    [Test]
    public void Kamion_Lassitas_NullaAla_HibaUzenet()
    {
        Kattint("kamion.lassitas()", "100");

        Assert.That(Szoveg("kamionHibaUzenet"), Is.EqualTo("A minimum sebesség 0 km/h, nem lehet ennyit lassítani!"), "A 0 km/h alá lassításnál nem jelent meg a hibaüzenet!");
        Assert.That(Szoveg("kamionJelenlegiSebesseg"), Is.EqualTo("Jelenlegi sebesség: 75 km/h"), "Hibás lassításnál nem változhat a sebesség!");
        Assert.That(Szoveg("kamionJelenlegiUzemanyag"), Is.EqualTo("Jelenlegi üzemanyag szint: 40%"), "Hibás lassításnál nem változhat az üzemanyag!");
    }

    [Test]
    public void Kamion_Lerakodas_MenetKozben_HibaUzenet()
    {
        Kattint("kamion.lerakodas()", "2");

        Assert.That(Szoveg("kamionHibaUzenet"), Is.EqualTo("Meg kell állnod (sebességednek 0 km/h-nak lennie), ahhoz hogy felrakodj!"), "Menet közbeni lerakodásnál nem jelent meg a hibaüzenet!");
        Assert.That(Szoveg("kamionJelenlegiRakomany"), Does.EndWith("3 tonna"), "Menet közben nem változhat a rakomány!");
    }

    [TestCase("abc")]
    [TestCase("0")]
    [TestCase("140")]
    public void Kamion_Gyorsitas_HibasErtek_Figyelmeztetes(string ertek)
    {
        Kattint("kamion.gyorsitas()", ertek);

        Assert.That(Felugro(), Is.EqualTo("Hibás vagy üres paramétert adtál meg!"), $"Hibás értéknél ({ertek}) nem jelent meg a figyelmeztetés!");
        Assert.That(Szoveg("kamionJelenlegiSebesseg"), Is.EqualTo("Jelenlegi sebesség: 75 km/h"), "Hibás értéknél nem változhat a sebesség!");
    }

    [TestCase("abc")]
    [TestCase("0")]
    [TestCase("140")]
    public void Kamion_Lassitas_HibasErtek_Figyelmeztetes(string ertek)
    {
        Kattint("kamion.lassitas()", ertek);

        Assert.That(Felugro(), Is.EqualTo("Hibás vagy üres paramétert adtál meg!"), $"Hibás értéknél ({ertek}) nem jelent meg a figyelmeztetés!");
        Assert.That(Szoveg("kamionJelenlegiSebesseg"), Is.EqualTo("Jelenlegi sebesség: 75 km/h"), "Hibás értéknél nem változhat a sebesség!");
    }

    [TestCase("abc")]
    [TestCase("0")]
    [TestCase("12")]
    public void Kamion_Felrakodas_HibasErtek_Figyelmeztetes(string ertek)
    {
        Kattint("kamion.felrakodas()", ertek);

        Assert.That(Felugro(), Is.EqualTo("Hibás vagy üres paramétert adtál meg!"), $"Hibás értéknél ({ertek}) nem jelent meg a figyelmeztetés!");
        Assert.That(Szoveg("kamionJelenlegiRakomany"), Does.EndWith("3 tonna"), "Hibás értéknél nem változhat a rakomány!");
    }

    [TestCase("abc")]
    [TestCase("0")]
    [TestCase("12")]
    public void Kamion_Lerakodas_HibasErtek_Figyelmeztetes(string ertek)
    {
        Kattint("kamion.lerakodas()", ertek);

        Assert.That(Felugro(), Is.EqualTo("Hibás vagy üres paramétert adtál meg!"), $"Hibás értéknél ({ertek}) nem jelent meg a figyelmeztetés!");
        Assert.That(Szoveg("kamionJelenlegiRakomany"), Does.EndWith("3 tonna"), "Hibás értéknél nem változhat a rakomány!");
    }
}
