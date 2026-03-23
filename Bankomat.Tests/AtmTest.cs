using ATM;
using Bankomat.Tests;
namespace AtmTest;

public class AccountTest
{

    private Account account = new Account(5000);

    [Fact]
    public void DepositTest()
    {
        account.Deposit(5000);
        Assert.Equal(10000, account.GetBalance());
    }

    [Fact]
    public void WithdrawTest()
    {
        account.Withdraw(5000);
        Assert.Equal(0, account.GetBalance());
    }
}

public class CardTest
{
    
    private AtmService atm;
    private Account account;
    private Card card;

    public CardTest()
    {
        atm = new AtmService(11000);
        account = new Account(9000);
        card = new Card("1234-5678", "0123", account);
    }

    [Fact]
    public void InsertCardTest()
    {
        atm.InsertCard(card);
        Assert.True(atm.HasCardInserted);
    }

    [Fact]
    public void PinTest()
    {
        atm.InsertCard(card);
        Assert.False(atm.EnterPin("6445"));
        Assert.True(atm.EnterPin("0123"));
    }

    [Fact]
    public void CardWithdrawalTest()
    {
        atm.InsertCard(card);
        atm.EnterPin("0123");
        atm.Withdraw(5000);
        Assert.Equal(atm.GetBalance(), account.GetBalance());
    }

    [Fact]
    public void CardBalanceTest()
    {
        atm.InsertCard(card);
        atm.EnterPin("0123");
        atm.Withdraw(5000);
        Assert.Equal(4000, account.GetBalance());
    }

    [Fact]
    public void EjectCardTest()
    {
        atm.InsertCard(card);
        atm.EnterPin("0123");
        atm.EjectCard();
        Assert.Throws<InvalidOperationException>(() => atm.GetBalance());
    }

    [Fact]
    public void CardWithdrawalOverLimit()
    {
        atm.InsertCard(card);
        atm.EnterPin("0123");
        atm.Withdraw(12000);

        Assert.True(account.GetBalance() > 0);
    }

}
