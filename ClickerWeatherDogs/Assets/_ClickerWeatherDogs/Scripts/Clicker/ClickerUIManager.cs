using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class ClickerUIManager : MonoBehaviour
{
  [SerializeField] private Button _clickButton;
  [SerializeField] private TextMeshProUGUI _cointText;
  [SerializeField] private TextMeshProUGUI _energyText;

  [Space]
  [SerializeField] private Transform _coinSpawnPoint;
  [SerializeField] private Transform _coinTargetPoint;

  [Inject] private readonly ClickerController controller;
  [Inject] private readonly CoinView.Pool coinPool;

  private Camera mainCamera;

  private void Awake()
  {
    mainCamera = Camera.main;
  }

  private void Start()
  {
    _clickButton.onClick.AddListener(OnClick);

    controller.OnCoinsChanged += UpdateCoins;
    controller.OnEnergyChanged += UpdateEnergy;
    controller.OnClickAnimation += () => PlayClickAnimation(false);
    controller.OnCollectAnimation += () => PlayClickAnimation(true);
  }

  private void OnDestroy()
  {
    _clickButton.onClick.RemoveListener(OnClick);

    controller.OnCoinsChanged -= UpdateCoins;
    controller.OnEnergyChanged -= UpdateEnergy;
    controller.OnClickAnimation -= () => PlayClickAnimation(false);
    controller.OnCollectAnimation -= () => PlayClickAnimation(true);
  }

  private void OnClick()
  {
    controller.OnClick();
    controller.PlayClickParticles(mainCamera.ScreenToWorldPoint(Input.mousePosition));
  }

  private void UpdateCoins(int parValue)
  {
    _cointText.text = $"Coins: {parValue}";
  }

  private void UpdateEnergy(int parValue)
  {
    _energyText.text = $"Energy: {parValue}";
  }

  private void PlayClickAnimation(bool parAuto)
  {
    PlayCollectAnimation(parAuto);

    _clickButton.transform.DOKill();
    _clickButton.transform.localScale = Vector3.one;

    _clickButton.transform
        .DOPunchScale(Vector3.one * -0.1f, 0.2f, vibrato: 1, elasticity: 0.5f);
  }

  private void PlayCollectAnimation(bool parAuto)
  {
    if (_coinSpawnPoint == null || _coinTargetPoint == null || !gameObject.activeSelf)
      return;

    var coin = coinPool.Spawn();
    coin.transform.position = parAuto ? _coinSpawnPoint.position : mainCamera.ScreenToWorldPoint(Input.mousePosition);
    coin.Play(_coinTargetPoint.position);
  }
}