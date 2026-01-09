using Hattrick.Domain.Finances;

namespace Hattrick.UnitTests.Domain.Finances;

public class MoneyTests
{
    [Fact]
    public void Create_WithValidAmountAndCurrency_SetsProperties()
    {
        // Arrange & Act
        var money = new Money(1000m, "EUR");

        // Assert
        Assert.Equal(1000m, money.Amount);
        Assert.Equal("EUR", money.Currency);
    }

    [Fact]
    public void Create_WithValidAmountAndDefaultCurrency_UsesEUR()
    {
        // Arrange & Act
        var money = new Money(500m);

        // Assert
        Assert.Equal(500m, money.Amount);
        Assert.Equal("EUR", money.Currency);
    }

    [Fact]
    public void Create_WithZeroAmount_ShouldWork()
    {
        // Arrange & Act
        var money = new Money(0m, "USD");

        // Assert
        Assert.Equal(0m, money.Amount);
        Assert.Equal("USD", money.Currency);
    }

    [Fact]
    public void Create_WithNegativeAmount_ShouldWork()
    {
        // Arrange & Act
        var money = new Money(-500m, "GBP");

        // Assert
        Assert.Equal(-500m, money.Amount);
        Assert.Equal("GBP", money.Currency);
    }

    [Fact]
    public void Create_WithDifferentCurrencies_ShouldWork()
    {
        // Arrange & Act
        var eur = new Money(100m, "EUR");
        var usd = new Money(100m, "USD");
        var gbp = new Money(100m, "GBP");

        // Assert
        Assert.Equal("EUR", eur.Currency);
        Assert.Equal("USD", usd.Currency);
        Assert.Equal("GBP", gbp.Currency);
    }

    [Fact]
    public void Zero_WithDefaultCurrency_ReturnsZeroEUR()
    {
        // Act
        var money = Money.Zero();

        // Assert
        Assert.Equal(0m, money.Amount);
        Assert.Equal("EUR", money.Currency);
    }

    [Fact]
    public void Zero_WithSpecificCurrency_ReturnsZeroWithCurrency()
    {
        // Act
        var moneyUSD = Money.Zero("USD");
        var moneyGBP = Money.Zero("GBP");

        // Assert
        Assert.Equal(0m, moneyUSD.Amount);
        Assert.Equal("USD", moneyUSD.Currency);
        Assert.Equal(0m, moneyGBP.Amount);
        Assert.Equal("GBP", moneyGBP.Currency);
    }

    [Fact]
    public void Addition_WithSameCurrency_ShouldSucceed()
    {
        // Arrange
        var money1 = new Money(1000m, "EUR");
        var money2 = new Money(500m, "EUR");

        // Act
        var result = money1 + money2;

        // Assert
        Assert.Equal(1500m, result.Amount);
        Assert.Equal("EUR", result.Currency);
    }

    [Fact]
    public void Addition_WithDifferentCurrencies_ShouldThrow()
    {
        // Arrange
        var money1 = new Money(1000m, "EUR");
        var money2 = new Money(500m, "USD");

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => money1 + money2);
        Assert.Contains("Currency mismatch", ex.Message);
    }

    [Fact]
    public void Addition_WithNegativeNumbers_ShouldWork()
    {
        // Arrange
        var money1 = new Money(1000m, "EUR");
        var money2 = new Money(-300m, "EUR");

        // Act
        var result = money1 + money2;

        // Assert
        Assert.Equal(700m, result.Amount);
    }

    [Fact]
    public void Addition_MultipleOperations_ShouldChain()
    {
        // Arrange
        var m1 = new Money(100m, "EUR");
        var m2 = new Money(200m, "EUR");
        var m3 = new Money(150m, "EUR");

        // Act
        var result = m1 + m2 + m3;

        // Assert
        Assert.Equal(450m, result.Amount);
    }

    [Fact]
    public void Subtraction_WithSameCurrency_ShouldSucceed()
    {
        // Arrange
        var money1 = new Money(1000m, "EUR");
        var money2 = new Money(300m, "EUR");

        // Act
        var result = money1 - money2;

        // Assert
        Assert.Equal(700m, result.Amount);
        Assert.Equal("EUR", result.Currency);
    }

    [Fact]
    public void Subtraction_ResultingInNegative_ShouldWork()
    {
        // Arrange
        var money1 = new Money(300m, "EUR");
        var money2 = new Money(500m, "EUR");

        // Act
        var result = money1 - money2;

        // Assert
        Assert.Equal(-200m, result.Amount);
    }

    [Fact]
    public void Subtraction_WithDifferentCurrencies_ShouldThrow()
    {
        // Arrange
        var money1 = new Money(1000m, "EUR");
        var money2 = new Money(500m, "USD");

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => money1 - money2);
        Assert.Contains("Currency mismatch", ex.Message);
    }

    [Fact]
    public void Subtraction_FromZero_ShouldWork()
    {
        // Arrange
        var money1 = Money.Zero("EUR");
        var money2 = new Money(500m, "EUR");

        // Act
        var result = money1 - money2;

        // Assert
        Assert.Equal(-500m, result.Amount);
    }

    [Fact]
    public void Multiplication_MoneyTimesDecimal_ShouldSucceed()
    {
        // Arrange
        var money = new Money(100m, "EUR");

        // Act
        var result = money * 2.5m;

        // Assert
        Assert.Equal(250m, result.Amount);
        Assert.Equal("EUR", result.Currency);
    }

    [Fact]
    public void Multiplication_DecimalTimesMoney_ShouldSucceed()
    {
        // Arrange
        var money = new Money(100m, "USD");

        // Act
        var result = 2.5m * money;

        // Assert
        Assert.Equal(250m, result.Amount);
        Assert.Equal("USD", result.Currency);
    }

    [Fact]
    public void Multiplication_WithZeroFactor_ShouldReturnZero()
    {
        // Arrange
        var money = new Money(100m, "EUR");

        // Act
        var result = money * 0m;

        // Assert
        Assert.Equal(0m, result.Amount);
    }

    [Fact]
    public void Multiplication_WithNegativeFactor_ShouldReturnNegative()
    {
        // Arrange
        var money = new Money(100m, "EUR");

        // Act
        var result = money * (-2m);

        // Assert
        Assert.Equal(-200m, result.Amount);
    }

    [Fact]
    public void Multiplication_WithFractionFactor_ShouldWork()
    {
        // Arrange
        var money = new Money(100m, "EUR");

        // Act
        var result = money * 0.5m;

        // Assert
        Assert.Equal(50m, result.Amount);
    }

    [Fact]
    public void Division_MoneyByDecimal_ShouldSucceed()
    {
        // Arrange
        var money = new Money(100m, "EUR");

        // Act
        var result = money / 2m;

        // Assert
        Assert.Equal(50m, result.Amount);
        Assert.Equal("EUR", result.Currency);
    }

    [Fact]
    public void Division_WithZeroDivisor_ShouldThrowDivideByZeroException()
    {
        // Arrange
        var money = new Money(100m, "EUR");

        // Act & Assert
        Assert.Throws<DivideByZeroException>(() => money / 0m);
    }

    [Fact]
    public void Division_WithNegativeDivisor_ShouldReturnNegative()
    {
        // Arrange
        var money = new Money(100m, "EUR");

        // Act
        var result = money / (-2m);

        // Assert
        Assert.Equal(-50m, result.Amount);
    }

    [Fact]
    public void Division_ResultingInDecimal_ShouldWork()
    {
        // Arrange
        var money = new Money(100m, "EUR");

        // Act
        var result = money / 3m;

        // Assert
        Assert.Equal(100m / 3m, result.Amount);
    }

    [Fact]
    public void IsNegative_WithPositiveAmount_ReturnsFalse()
    {
        // Arrange
        var money = new Money(100m, "EUR");

        // Act & Assert
        Assert.False(money.IsNegative);
    }

    [Fact]
    public void IsNegative_WithZeroAmount_ReturnsFalse()
    {
        // Arrange
        var money = Money.Zero("EUR");

        // Act & Assert
        Assert.False(money.IsNegative);
    }

    [Fact]
    public void IsNegative_WithNegativeAmount_ReturnsTrue()
    {
        // Arrange
        var money = new Money(-100m, "EUR");

        // Act & Assert
        Assert.True(money.IsNegative);
    }

    [Fact]
    public void ComplexCalculation_CombiningOperations_ShouldWork()
    {
        // Arrange
        var initial = new Money(1000m, "EUR");
        var bonus = new Money(500m, "EUR");
        var expense = new Money(200m, "EUR");

        // Act
        var result = (initial + bonus - expense) * 0.9m;

        // Assert
        Assert.Equal((1000m + 500m - 200m) * 0.9m, result.Amount);
        Assert.Equal("EUR", result.Currency);
    }

    [Fact]
    public void Money_IsRecord_SupportsValueEquality()
    {
        // Arrange
        var money1 = new Money(100m, "EUR");
        var money2 = new Money(100m, "EUR");
        var money3 = new Money(200m, "EUR");

        // Act & Assert
        Assert.Equal(money1, money2);
        Assert.NotEqual(money1, money3);
    }

    [Fact]
    public void Money_IsRecord_SupportsHashCode()
    {
        // Arrange
        var money1 = new Money(100m, "EUR");
        var money2 = new Money(100m, "EUR");

        // Act
        var hash1 = money1.GetHashCode();
        var hash2 = money2.GetHashCode();

        // Assert - Same values should have same hash
        Assert.Equal(hash1, hash2);
    }

    [Fact]
    public void Money_CanBeUsedInCollections()
    {
        // Arrange
        var moneyList = new List<Money>
        {
            new Money(100m, "EUR"),
            new Money(200m, "EUR"),
            new Money(100m, "EUR") // Duplicate
        };

        // Act & Assert
        Assert.Equal(3, moneyList.Count);
        Assert.Contains(new Money(100m, "EUR"), moneyList);
    }

    [Fact]
    public void Addition_BothOperatorsCommutative_ShouldBeEqual()
    {
        // Arrange
        var money1 = new Money(100m, "EUR");
        var money2 = new Money(50m, "EUR");

        // Act
        var result1 = money1 + money2;
        var result2 = money2 + money1;

        // Assert
        Assert.Equal(result1, result2);
    }

    [Fact]
    public void Multiplication_BothWays_ShouldBeEqual()
    {
        // Arrange
        var money = new Money(100m, "EUR");
        var factor = 2.5m;

        // Act
        var result1 = money * factor;
        var result2 = factor * money;

        // Assert
        Assert.Equal(result1, result2);
    }

    [Fact]
    public void LargeAmounts_ShouldWork()
    {
        // Arrange & Act
        var money = new Money(decimal.MaxValue, "EUR");

        // Assert
        Assert.Equal(decimal.MaxValue, money.Amount);
    }

    [Fact]
    public void SmallAmounts_ShouldWork()
    {
        // Arrange & Act
        var money = new Money(0.01m, "EUR");

        // Assert
        Assert.Equal(0.01m, money.Amount);
    }

    [Fact]
    public void Currency_IsCaseSensitive_DifferentCasesAreDifferent()
    {
        // Arrange
        var money1 = new Money(100m, "EUR");
        var money2 = new Money(100m, "eur");

        // Act & Assert - They should be different because currency is case-sensitive
        Assert.NotEqual(money1, money2);
    }

    [Fact]
    public void Addition_CurrencyMismatchEURandUSD_ThrowsCorrectly()
    {
        // Arrange
        var eur = new Money(100m, "EUR");
        var usd = new Money(100m, "USD");

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => eur + usd);
        Assert.Equal("Currency mismatch.", ex.Message);
    }

    [Fact]
    public void Subtraction_CurrencyMismatchGBPandJPY_ThrowsCorrectly()
    {
        // Arrange
        var gbp = new Money(100m, "GBP");
        var jpy = new Money(100m, "JPY");

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() => gbp - jpy);
        Assert.Equal("Currency mismatch.", ex.Message);
    }
}
