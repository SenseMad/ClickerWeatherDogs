using System;
using System.Collections;
using UnityEngine;
using Zenject;

public class ClickerController : MonoBehaviour
{
  [Inject] private readonly IWalletService wallet;
  [Inject] private readonly IEnergyService energy;
  [Inject] private readonly ClickerConfig config;

  [Inject] private readonly AudioSourcePool audioPool;
  [Inject] private readonly ParticleSystemPool particlePool;

  private Camera mainCamera;

  private float autoCollectTimer;
  private float energyRestoreTimer;

  public event Action<int> OnCoinsChanged;
  public event Action<int> OnEnergyChanged;
  public event Action OnClickAnimation;
  public event Action OnCollectAnimation;

  private void Awake()
  {
    mainCamera = Camera.main;
  }

  private void Update()
  {
    autoCollectTimer += Time.deltaTime;
    energyRestoreTimer += Time.deltaTime;

    if (autoCollectTimer >= config.AutoCollectInterval)
    {
      autoCollectTimer = 0;
      AutoCollect();
    }

    if (energyRestoreTimer >= config.EnergyRestoreInterval)
    {
      energyRestoreTimer = 0;
      RestoreEnergy();
    }
  }

  public void OnClick()
  {
    if (!TryCollect(config.CoinsPerClick, config.EnergyPerClick))
      return;

    OnClickAnimation?.Invoke();
    PlayClickSound();
  }

  public void PlayClickParticles(Vector3 parPosition)
  {
    if (config.ClickParticlePrefab == null)
      return;

    var particleSystem = particlePool.Spawn();
    particleSystem.transform.position = parPosition;
    particleSystem.Play();

    StartCoroutine(ReleaseAfter(particleSystem, particleSystem.main.duration + particleSystem.main.startLifetime.constantMax));
  }

  private void AutoCollect()
  {
    if (!TryCollect(config.AutoCollectCoins, config.AutoCollectEnergyCost))
      return;

    OnCollectAnimation?.Invoke();
  }

  private void RestoreEnergy()
  {
    energy.Restore(config.EnergyRestoreAmount, config.MaxEnergy);
    OnEnergyChanged?.Invoke(energy.Energy);
  }

  private void PlayClickSound()
  {
    if (config.ClickSound == null)
      return;

    var audioSource = audioPool.Spawn();
    audioSource.transform.position = mainCamera.transform.position;
    audioSource.clip = config.ClickSound;
    audioSource.Play();

    StartCoroutine(ReleaseAfter(audioSource, audioSource.clip.length));
  }

  private bool TryCollect(int parCoinsAmount, int parEnergyCost)
  {
    if (!energy.Spend(parEnergyCost))
      return false;

    wallet.AddCoins(parCoinsAmount);
    OnCoinsChanged?.Invoke(wallet.Coins);
    OnEnergyChanged?.Invoke(energy.Energy);
    return true;
  }

  private IEnumerator ReleaseAfter(AudioSource parAudioSource, float parDelay)
  {
    yield return new WaitForSeconds(parDelay);
    audioPool.Despawn(parAudioSource);
  }

  private IEnumerator ReleaseAfter(ParticleSystem parParticleSystem, float parDelay)
  {
    yield return new WaitForSeconds(parDelay);
    particlePool.Despawn(parParticleSystem);
  }
}