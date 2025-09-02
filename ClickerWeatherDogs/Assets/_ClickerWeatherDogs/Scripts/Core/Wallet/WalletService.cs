using System;

public class WalletService : IWalletService
{
  public int Coins { get; private set; }

  public event Action<int> OnChangeCoins;

  public void AddCoins(int parAmount)
  {
    Coins += parAmount;
    OnChangeCoins?.Invoke(Coins);
  }
}