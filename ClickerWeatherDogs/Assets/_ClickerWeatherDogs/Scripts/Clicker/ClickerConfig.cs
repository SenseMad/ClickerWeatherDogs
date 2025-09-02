using UnityEngine;

[CreateAssetMenu(fileName = "ClickerConfig", menuName = "Configs/ClickerConfig")]
public class ClickerConfig : ScriptableObject
{
  [field: Header("Coins")]
  [field: SerializeField, Min(0)] public int CoinsPerClick { get; private set; } = 1;
  [field: SerializeField, Min(0)] public int AutoCollectCoins { get; private set; } = 1;
  [field: SerializeField, Min(0)] public float AutoCollectInterval { get; private set; } = 3f;

  [field: Header("Energy")]
  [field: SerializeField, Min(0)] public int EnergyPerClick { get; private set; } = 1;
  [field: SerializeField, Min(0)] public int AutoCollectEnergyCost { get; private set; } = 1;
  [field: SerializeField, Min(0)] public int MaxEnergy { get; private set; } = 1000;
  [field: SerializeField, Min(0)] public float EnergyRestoreInterval { get; private set; } = 10f;
  [field: SerializeField, Min(0)] public int EnergyRestoreAmount { get; private set; } = 10;

  [field: Header("Coins Click Settings")]
  [field: SerializeField] public CoinView ClickCoinPrefab { get; private set; }
  [field: SerializeField] public AudioSource ClickSoundPrefab { get; private set; }
  [field: SerializeField] public ParticleSystem ClickParticlePrefab { get; private set; }
  [field: SerializeField] public AudioClip ClickSound { get; private set; }
}