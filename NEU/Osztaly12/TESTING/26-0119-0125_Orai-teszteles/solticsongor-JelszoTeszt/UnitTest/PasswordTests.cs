using passLib;

namespace solticsongor_JelszoTeszt;

[TestClass]
public class PasswordTests
{
    [TestMethod]
    public void HelyesJelszo_JoBemenet_True()
    {
        string pwd = "Password123";
        bool result = Password.IsValid(pwd);
        Assert.IsTrue(result, "A jelszónak érvényesnek kellene lennie.");
    }

    [TestMethod]
    public void Helytelen_NincsKisbetu_False()
    {
        string pwd = "PASSWORD123";
        bool result = Password.IsValid(pwd);
        Assert.IsFalse(result, "Hiba: Hiányzó kisbetű esetén False-t kellene adnia.");
    }

    [TestMethod]
    public void Helytelen_NincsNagybetu_False()
    {
        string pwd = "password123";
        bool result = Password.IsValid(pwd);
        Assert.IsFalse(result, "Hiba: Hiányzó nagybetű esetén False-t kellene adnia.");
    }

    [TestMethod]
    public void Helytelen_NincsSzam_False()
    {
        string pwd = "PasswordTest";
        bool result = Password.IsValid(pwd);
        Assert.IsFalse(result, "Hiba: Hiányzó szám esetén False-t kellene adnia.");
    }

    [TestMethod]
    public void Helytelen_Rovid_False()
    {
        string pwd = "Pass1";
        bool result = Password.IsValid(pwd);
        Assert.IsFalse(result, "Hiba: Túl rövid jelszó esetén False-t kellene adnia.");
    }

    
    [TestMethod]
    public void EdgeCase_CsakEkezetesKisbetu_True()
    {
        string pwd = "ÁRVÍZTŰRŐé123";
        bool result = Password.IsValid(pwd);
        Assert.IsTrue(result, "Az ékezetes kisbetűt is el kellene fogadnia.");
    }

    [TestMethod]
    public void EdgeCase_CsakEkezetesNagybetu_True()
    {
        string pwd = "árvíztűrőÉ123";
        bool result = Password.IsValid(pwd);
        Assert.IsTrue(result, "Az ékezetes nagybetűt is el kellene fogadnia.");
    }

    [TestMethod]
    public void EdgeCase_UnicodeHossz_False()
    {
        string pwd = "A1a" + "\uD83D\uDE00";
        
        bool result = Password.IsValid(pwd);
        Assert.IsFalse(result, "A karakterszám alapján (ami < 6) érvénytelennek kell lennie.");
    }
}