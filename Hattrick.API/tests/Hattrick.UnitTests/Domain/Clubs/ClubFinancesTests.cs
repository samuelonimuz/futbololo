using Hattrick.Domain.Clubs;
using Hattrick.Domain.Finances;

namespace Hattrick.UnitTests.Domain.Clubs;

public class ClubFinancesTests
{
    [Fact]
    public void Create_WithValidValues_ShouldCreateClubFinances()
    {
        // Arrange & Act
        var finances = ClubFinances.Create(10000m, 5000m, 3000m, "EUR");

        // Assert
        Assert.NotNull(finances);
        Assert.Equal(10000m, finances.Balance.Amount);
        Assert.Equal("EUR", finances.Balance.Currency);
        Assert.Equal(5000m, finances.TransferBudget.Amount);
        Assert.Equal("EUR", finances.TransferBudget.Currency);
        Assert.Equal(3000m, finances.WageBudget.Amount);
        Assert.Equal("EUR", finances.WageBudget.Currency);
    }

    [Fact]
    public void Create_WithDefaultCurrency_ShouldUseEUR()
    {
        // Arrange & Act
        var finances = ClubFinances.Create(1000m, 500m, 300m);

        // Assert
        Assert.Equal("EUR", finances.Balance.Currency);
        Assert.Equal("EUR", finances.TransferBudget.Currency);
        Assert.Equal("EUR", finances.WageBudget.Currency);
    }

    [Fact]
    public void Create_WithNegativeBalance_ShouldThrow()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ClubFinances.Create(-1000m, 500m, 300m, "EUR"));
    }

    [Fact]
    public void Create_WithNegativeTransferBudget_ShouldThrow()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ClubFinances.Create(1000m, -500m, 300m, "EUR"));
    }

    [Fact]
    public void Create_WithNegativeWageBudget_ShouldThrow()
    {
        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ClubFinances.Create(1000m, 500m, -300m, "EUR"));
    }

    [Fact]
    public void Create_WithZeroValues_ShouldSucceed()
    {
        // Arrange & Act
        var finances = ClubFinances.Create(0m, 0m, 0m, "EUR");

        // Assert
        Assert.Equal(0m, finances.Balance.Amount);
        Assert.Equal(0m, finances.TransferBudget.Amount);
        Assert.Equal(0m, finances.WageBudget.Amount);
    }

    [Fact]
    public void AddBalance_WithPositiveAmount_ShouldIncreaseBalance()
    {
        // Arrange
        var finances = ClubFinances.Create(1000m, 500m, 300m, "EUR");

        // Act
        finances.AddBalance(new Money(500m, "EUR"));

        // Assert
        Assert.Equal(1500m, finances.Balance.Amount);
    }

    [Fact]
    public void AddBalance_WithZeroAmount_ShouldThrow()
    {
        // Arrange
        var finances = ClubFinances.Create(1000m, 500m, 300m, "EUR");

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            finances.AddBalance(new Money(0m, "EUR")));
    }

    [Fact]
    public void AddBalance_WithNegativeAmount_ShouldThrow()
    {
        // Arrange
        var finances = ClubFinances.Create(1000m, 500m, 300m, "EUR");

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            finances.AddBalance(new Money(-100m, "EUR")));
    }

    [Fact]
    public void SpendBalance_WithSufficientBalance_ShouldDecreaseBalance()
    {
        // Arrange
        var finances = ClubFinances.Create(1000m, 500m, 300m, "EUR");

        // Act
        finances.SpendBalance(new Money(400m, "EUR"));

        // Assert
        Assert.Equal(600m, finances.Balance.Amount);
    }

    [Fact]
    public void SpendBalance_WithInsufficientBalance_ShouldThrow()
    {
        // Arrange
        var finances = ClubFinances.Create(1000m, 500m, 300m, "EUR");

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() =>
            finances.SpendBalance(new Money(1500m, "EUR")));
        
        Assert.Contains("Not enough balance", ex.Message);
    }

    [Fact]
    public void SpendBalance_WithZeroAmount_ShouldThrow()
    {
        // Arrange
        var finances = ClubFinances.Create(1000m, 500m, 300m, "EUR");

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            finances.SpendBalance(new Money(0m, "EUR")));
    }

    [Fact]
    public void SpendBalance_WithNegativeAmount_ShouldThrow()
    {
        // Arrange
        var finances = ClubFinances.Create(1000m, 500m, 300m, "EUR");

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            finances.SpendBalance(new Money(-100m, "EUR")));
    }

    [Fact]
    public void SpendTransfer_WithSufficientBudget_ShouldDecreaseTransferBudget()
    {
        // Arrange
        var finances = ClubFinances.Create(10000m, 5000m, 3000m, "EUR");

        // Act
        finances.SpendTransfer(new Money(2000m, "EUR"));

        // Assert
        Assert.Equal(3000m, finances.TransferBudget.Amount);
    }

    [Fact]
    public void SpendTransfer_WithInsufficientBudget_ShouldThrow()
    {
        // Arrange
        var finances = ClubFinances.Create(10000m, 1000m, 3000m, "EUR");

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() =>
            finances.SpendTransfer(new Money(2000m, "EUR")));
        
        Assert.Contains("Insufficient transfer budget", ex.Message);
    }

    [Fact]
    public void SpendTransfer_WithNegativeAmount_ShouldThrow()
    {
        // Arrange
        var finances = ClubFinances.Create(10000m, 5000m, 3000m, "EUR");

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            finances.SpendTransfer(new Money(-100m, "EUR")));
    }

    [Fact]
    public void SpendTransfer_WithCurrencyMismatch_ShouldThrow()
    {
        // Arrange
        var finances = ClubFinances.Create(10000m, 5000m, 3000m, "EUR");

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() =>
            finances.SpendTransfer(new Money(1000m, "USD")));
        
        Assert.Contains("Currency mismatch", ex.Message);
    }

    [Fact]
    public void SpendTransfer_WithZeroAmount_ShouldSucceed()
    {
        // Arrange
        var finances = ClubFinances.Create(10000m, 5000m, 3000m, "EUR");

        // Act
        finances.SpendTransfer(new Money(0m, "EUR"));

        // Assert
        Assert.Equal(5000m, finances.TransferBudget.Amount);
    }

    [Fact]
    public void SpendWage_WithSufficientBudgets_ShouldDecreaseBothBudgetAndBalance()
    {
        // Arrange
        var finances = ClubFinances.Create(10000m, 5000m, 3000m, "EUR");

        // Act
        finances.SpendWage(new Money(500m, "EUR"));

        // Assert
        Assert.Equal(9500m, finances.Balance.Amount);
        Assert.Equal(2500m, finances.WageBudget.Amount);
    }

    [Fact]
    public void SpendWage_WithInsufficientWageBudget_ShouldThrow()
    {
        // Arrange
        var finances = ClubFinances.Create(10000m, 5000m, 1000m, "EUR");

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() =>
            finances.SpendWage(new Money(2000m, "EUR")));
        
        Assert.Contains("Not enough wage budget", ex.Message);
    }

    [Fact]
    public void SpendWage_WithInsufficientBalance_ShouldThrow()
    {
        // Arrange
        var finances = ClubFinances.Create(500m, 5000m, 3000m, "EUR");

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() =>
            finances.SpendWage(new Money(1000m, "EUR")));
        
        Assert.Contains("Not enough balance", ex.Message);
    }

    [Fact]
    public void SpendWage_WithZeroAmount_ShouldThrow()
    {
        // Arrange
        var finances = ClubFinances.Create(10000m, 5000m, 3000m, "EUR");

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            finances.SpendWage(new Money(0m, "EUR")));
    }

    [Fact]
    public void SpendWage_WithNegativeAmount_ShouldThrow()
    {
        // Arrange
        var finances = ClubFinances.Create(10000m, 5000m, 3000m, "EUR");

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            finances.SpendWage(new Money(-100m, "EUR")));
    }

    [Fact]
    public void SpendWage_WithCurrencyMismatch_ShouldThrow()
    {
        // Arrange
        var finances = ClubFinances.Create(10000m, 5000m, 3000m, "EUR");

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() =>
            finances.SpendWage(new Money(500m, "USD")));
        
        Assert.Contains("Currency mismatch", ex.Message);
    }

    [Fact]
    public void AddWageBudget_WithPositiveAmount_ShouldIncreaseBothWageBudgetAndBalance()
    {
        // Arrange
        var finances = ClubFinances.Create(10000m, 5000m, 3000m, "EUR");

        // Act
        finances.AddWageBudget(new Money(1000m, "EUR"));

        // Assert
        Assert.Equal(11000m, finances.Balance.Amount);
        Assert.Equal(4000m, finances.WageBudget.Amount);
    }

    [Fact]
    public void AddWageBudget_WithZeroAmount_ShouldThrow()
    {
        // Arrange
        var finances = ClubFinances.Create(10000m, 5000m, 3000m, "EUR");

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            finances.AddWageBudget(new Money(0m, "EUR")));
    }

    [Fact]
    public void AddWageBudget_WithNegativeAmount_ShouldThrow()
    {
        // Arrange
        var finances = ClubFinances.Create(10000m, 5000m, 3000m, "EUR");

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            finances.AddWageBudget(new Money(-100m, "EUR")));
    }

    [Fact]
    public void AddWageBudget_WithCurrencyMismatch_ShouldThrow()
    {
        // Arrange
        var finances = ClubFinances.Create(10000m, 5000m, 3000m, "EUR");

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() =>
            finances.AddWageBudget(new Money(500m, "USD")));
        
        Assert.Contains("Currency mismatch", ex.Message);
    }

    [Fact]
    public void ReceiveTransfer_WithPositiveAmount_ShouldIncreaseTransferBudget()
    {
        // Arrange
        var finances = ClubFinances.Create(10000m, 5000m, 3000m, "EUR");

        // Act
        finances.ReceiveTransfer(new Money(2000m, "EUR"));

        // Assert
        Assert.Equal(7000m, finances.TransferBudget.Amount);
        Assert.Equal(10000m, finances.Balance.Amount); // Balance unchanged
    }

    [Fact]
    public void ReceiveTransfer_WithZeroAmount_ShouldSucceed()
    {
        // Arrange
        var finances = ClubFinances.Create(10000m, 5000m, 3000m, "EUR");

        // Act
        finances.ReceiveTransfer(new Money(0m, "EUR"));

        // Assert
        Assert.Equal(5000m, finances.TransferBudget.Amount);
    }

    [Fact]
    public void ReceiveTransfer_WithNegativeAmount_ShouldThrow()
    {
        // Arrange
        var finances = ClubFinances.Create(10000m, 5000m, 3000m, "EUR");

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            finances.ReceiveTransfer(new Money(-100m, "EUR")));
    }

    [Fact]
    public void ReceiveTransfer_WithCurrencyMismatch_ShouldThrow()
    {
        // Arrange
        var finances = ClubFinances.Create(10000m, 5000m, 3000m, "EUR");

        // Act & Assert
        var ex = Assert.Throws<InvalidOperationException>(() =>
            finances.ReceiveTransfer(new Money(1000m, "USD")));
        
        Assert.Contains("Currency mismatch", ex.Message);
    }

    [Fact]
    public void Constructor_WithCurrencyMismatch_BalanceAndTransferBudget_ShouldThrow()
    {
        // Arrange
        var balance = new Money(1000m, "EUR");
        var transferBudget = new Money(500m, "USD"); // Different currency
        var wageBudget = new Money(300m, "EUR");

        // Act & Assert - Use reflection to test private constructor
        var constructorInfo = typeof(ClubFinances).GetConstructor(
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
            null,
            new[] { typeof(Money), typeof(Money), typeof(Money) },
            null);

        Assert.NotNull(constructorInfo);

        var ex = Assert.Throws<System.Reflection.TargetInvocationException>(() =>
            constructorInfo.Invoke(new object[] { balance, transferBudget, wageBudget }));

        Assert.IsType<InvalidOperationException>(ex.InnerException);
        Assert.Contains("Currency mismatch", ex.InnerException!.Message);
    }

    [Fact]
    public void Constructor_WithCurrencyMismatch_BalanceAndWageBudget_ShouldThrow()
    {
        // Arrange
        var balance = new Money(1000m, "EUR");
        var transferBudget = new Money(500m, "EUR");
        var wageBudget = new Money(300m, "GBP"); // Different currency

        // Act & Assert - Use reflection to test private constructor
        var constructorInfo = typeof(ClubFinances).GetConstructor(
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
            null,
            new[] { typeof(Money), typeof(Money), typeof(Money) },
            null);

        Assert.NotNull(constructorInfo);

        var ex = Assert.Throws<System.Reflection.TargetInvocationException>(() =>
            constructorInfo.Invoke(new object[] { balance, transferBudget, wageBudget }));

        Assert.IsType<InvalidOperationException>(ex.InnerException);
        Assert.Contains("Currency mismatch", ex.InnerException!.Message);
    }

    [Fact]
    public void Constructor_WithNegativeBalance_ShouldThrow()
    {
        // Arrange
        var balance = new Money(-1000m, "EUR");
        var transferBudget = new Money(500m, "EUR");
        var wageBudget = new Money(300m, "EUR");

        // Act & Assert - Use reflection to test private constructor
        var constructorInfo = typeof(ClubFinances).GetConstructor(
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
            null,
            new[] { typeof(Money), typeof(Money), typeof(Money) },
            null);

        Assert.NotNull(constructorInfo);

        var ex = Assert.Throws<System.Reflection.TargetInvocationException>(() =>
            constructorInfo.Invoke(new object[] { balance, transferBudget, wageBudget }));

        Assert.IsType<ArgumentOutOfRangeException>(ex.InnerException);
    }

    [Fact]
    public void Constructor_WithNegativeTransferBudget_ShouldThrow()
    {
        // Arrange
        var balance = new Money(1000m, "EUR");
        var transferBudget = new Money(-500m, "EUR");
        var wageBudget = new Money(300m, "EUR");

        // Act & Assert - Use reflection to test private constructor
        var constructorInfo = typeof(ClubFinances).GetConstructor(
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
            null,
            new[] { typeof(Money), typeof(Money), typeof(Money) },
            null);

        Assert.NotNull(constructorInfo);

        var ex = Assert.Throws<System.Reflection.TargetInvocationException>(() =>
            constructorInfo.Invoke(new object[] { balance, transferBudget, wageBudget }));

        Assert.IsType<ArgumentOutOfRangeException>(ex.InnerException);
    }

    [Fact]
    public void Constructor_WithNegativeWageBudget_ShouldThrow()
    {
        // Arrange
        var balance = new Money(1000m, "EUR");
        var transferBudget = new Money(500m, "EUR");
        var wageBudget = new Money(-300m, "EUR");

        // Act & Assert - Use reflection to test private constructor
        var constructorInfo = typeof(ClubFinances).GetConstructor(
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
            null,
            new[] { typeof(Money), typeof(Money), typeof(Money) },
            null);

        Assert.NotNull(constructorInfo);

        var ex = Assert.Throws<System.Reflection.TargetInvocationException>(() =>
            constructorInfo.Invoke(new object[] { balance, transferBudget, wageBudget }));

        Assert.IsType<ArgumentOutOfRangeException>(ex.InnerException);
    }

    [Theory]
    [InlineData("EUR")]
    [InlineData("USD")]
    [InlineData("GBP")]
    public void Create_WithDifferentCurrencies_ShouldSetCorrectCurrency(string currency)
    {
        // Arrange & Act
        var finances = ClubFinances.Create(1000m, 500m, 300m, currency);

        // Assert
        Assert.Equal(currency, finances.Balance.Currency);
        Assert.Equal(currency, finances.TransferBudget.Currency);
        Assert.Equal(currency, finances.WageBudget.Currency);
    }

    [Fact]
    public void MultipleOperations_ShouldMaintainConsistentState()
    {
        // Arrange
        var finances = ClubFinances.Create(10000m, 5000m, 3000m, "EUR");

        // Act
        finances.AddBalance(new Money(2000m, "EUR"));           // Balance: 12000
        finances.SpendTransfer(new Money(1000m, "EUR"));        // Transfer: 4000
        finances.SpendWage(new Money(500m, "EUR"));             // Balance: 11500, Wage: 2500
        finances.ReceiveTransfer(new Money(3000m, "EUR"));      // Transfer: 7000
        finances.AddWageBudget(new Money(1000m, "EUR"));        // Balance: 12500, Wage: 3500

        // Assert
        Assert.Equal(12500m, finances.Balance.Amount);
        Assert.Equal(7000m, finances.TransferBudget.Amount);
        Assert.Equal(3500m, finances.WageBudget.Amount);
    }
}
