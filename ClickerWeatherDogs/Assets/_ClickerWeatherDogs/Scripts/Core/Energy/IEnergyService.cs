public interface IEnergyService
{
  int Energy { get; }
  int MaxEnergy { get; }

  bool Spend(int parAmount);
  void Restore(int parAmount, int parMaxEnergy);
}