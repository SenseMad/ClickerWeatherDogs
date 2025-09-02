public interface IWalletService
{
  int Coins { get; }
  void AddCoins(int parAmount);
}