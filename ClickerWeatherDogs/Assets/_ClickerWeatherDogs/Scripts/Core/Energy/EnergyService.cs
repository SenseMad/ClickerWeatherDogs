using UnityEngine;

public class EnergyService : IEnergyService
{
  public int Energy { get; private set; } = 1000;

  public int MaxEnergy { get; private set; } = 1000;

  public void Restore(int parAmount, int parMaxEnergy)
  {
    MaxEnergy = parMaxEnergy;
    Energy = Mathf.Min(Energy + parAmount, MaxEnergy);
  }

  public bool Spend(int parAmount)
  {
    if (Energy < parAmount)
      return false;

    Energy -= parAmount;
    return true;
  }
}