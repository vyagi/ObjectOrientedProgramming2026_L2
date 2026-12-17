using FluentAssertions;

namespace BusinessLogic.Tests;

public class BankAccountMock : BankAccount { }

public class BankAccountTests
{
    [Fact]
    public void New_bank_account_balance_should_be_zero()
    {
        var bankAccount = new BankAccountMock();

        bankAccount.Balance.Should().Be(0);
    }

    [Fact]
    public void Deposited_amount_should_be_added_to_balance()
    {
        var bankAccount = new BankAccountMock();

        bankAccount.Deposit(100);
        bankAccount.Deposit(150);

        bankAccount.Balance.Should().Be(250);
    }

    [Fact]
    public void Deposit_negative_amount_should_throw_exception()
    {
        var bankAccount = new BankAccountMock();

        var action = () => bankAccount.Deposit(-200);

        action.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Withdraw_returns_desired_amount_and_decreases_balance_if_enough_funds()
    {
        var bankAccount = new BankAccountMock();
        bankAccount.Deposit(300);

        var withdrawnAmount = bankAccount.Withdraw(200);

        bankAccount.Balance.Should().Be(100);
        withdrawnAmount.Should().Be(200);
    }

    [Fact]
    public void Withdraw_returns_balance_when_desired_amount_exceeds_it()
    {
        var bankAccount = new BankAccountMock();
        bankAccount.Deposit(300);

        var withdrawnAmount = bankAccount.Withdraw(500);

        bankAccount.Balance.Should().Be(0);
        withdrawnAmount.Should().Be(300);
    }

    [Fact]
    public void Withdraw_negative_amount_should_throw_exception()
    {
        var bankAccount = new BankAccountMock();

        var action = () => bankAccount.Withdraw(-200);

        action.Should().Throw<ArgumentException>();
    }
}
