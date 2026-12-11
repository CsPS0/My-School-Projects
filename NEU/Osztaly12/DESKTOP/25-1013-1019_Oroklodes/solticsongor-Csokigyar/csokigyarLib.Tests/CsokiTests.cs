namespace csokigyarLib.Tests
{
    public class CsokiTests
    {
        [Theory]
        [InlineData(51, true)]
        [InlineData(50, false)]
        [InlineData(0, false)]
        public void MegfeleloMinosegu_ShouldReturnCorrectValue(int kakao, bool vart)
        {
            var csoki = new Csoki("test", new string[] { }, kakao);
            var eredmeny = csoki.MegfeleloMinosegu;
            Assert.Equal(vart, eredmeny);
        }

        [Theory]
        [InlineData(81, true)]
        [InlineData(80, false)]
        [InlineData(55, false)]
        public void PremiumMegfeleloMinosegu_ShouldReturnCorrectValue(int kakao, bool vart)
        {
            var csoki = new PremiumCsoki("test", new string[] { }, kakao);
            Assert.Equal(vart, csoki.MegfeleloMinosegu);
        }

        [Fact]
        public void MegfeleloMinosegu_ShouldThrowException_WhenKakaoIsNegative()
        {
            var csoki = new Csoki("test", new string[] { }, -1);
            Assert.Throws<SilanyMinosegException>(() => csoki.MegfeleloMinosegu);
        }
    }
}