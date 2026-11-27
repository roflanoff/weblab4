using ASPNetCoreWebAPI.Models;

namespace ASPNetCoreWebAPI.Tests
{
    public class ValeraTests
    {
        [Fact]
        public void Work_ShouldIncreaseMoneyAndFatigue_WhenConditionsMet()
        {
            var valera = new Valera();
            valera.Work();

            valera.Money.Should().Be(100);
            valera.Fatigue.Should().Be(70);
            valera.Joy.Should().Be(-5);
        }

        [Fact]
        public void Work_ShouldDoNothing_WhenAlcoholOrFatigueTooHigh()
        {
            var valera = new Valera();
            valera.DrinkWithMarginals();
            valera.Work();

            valera.Money.Should().Be(-150);
        }

        [Fact]
        public void EnjoyNature_ShouldIncreaseJoyAndReduceAlcohol()
        {
            var valera = new Valera();
            valera.DrinkWineAndWatchSeries();
            valera.EnjoyNature();

            valera.Fatigue.Should().Be(20);
            valera.Alcohol.Should().Be(20);
        }

        [Fact]
        public void DrinkWineAndWatchSeries_ShouldChangeStateCorrectly()
        {
            var valera = new Valera();
            valera.DrinkWineAndWatchSeries();

            valera.Alcohol.Should().Be(30);
            valera.Health.Should().Be(95);
            valera.Money.Should().Be(-20);
        }

        [Fact]
        public void GoToBar_ShouldIncreaseAlcoholAndReduceMoney()
        {
            var valera = new Valera();
            valera.GoToBar();

            valera.Alcohol.Should().Be(60);
            valera.Money.Should().Be(-100);
            valera.Health.Should().Be(90);
        }

        [Fact]
        public void DrinkWithMarginals_ShouldCauseBigChanges()
        {
            var valera = new Valera();
            valera.DrinkWithMarginals();

            valera.Health.Should().Be(20);
            valera.Alcohol.Should().Be(90);
            valera.Money.Should().Be(-150);
        }

        [Fact]
        public void SingInMetro_ShouldGiveExtraMoney_WhenAlcoholBetween40And70()
        {
            var valera = new Valera();
            valera.GoToBar();
            valera.SingInMetro();

            valera.Money.Should().Be(-100 + 10 + 50);
        }

        [Fact]
        public void Sleep_ShouldRecoverHealthAndReduceFatigue()
        {
            var valera = new Valera();
            valera.GoToBar(); 
            valera.Sleep();

            valera.Health.Should().Be(90);
            valera.Fatigue.Should().Be(0);
            valera.Alcohol.Should().Be(10); 
        }
    }
}
