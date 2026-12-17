namespace BusinessLogic;

public class DebitAccount : BankAccount
{
    private static readonly decimal DebitLimit;

    public override decimal Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Withdraw amount must be positive.");

        if (amount <= _balance + DebitLimit)
        {
            _balance -= amount;
            return amount;
        }
        else
        {
            var amountToReturn = _balance + DebitLimit;
            _balance = -DebitLimit;
            return amountToReturn;
        }
    }
}
