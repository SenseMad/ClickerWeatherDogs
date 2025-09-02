using DG.Tweening;
using UnityEngine;
using Zenject;

public class CoinView : MonoBehaviour
{
  public class Pool : MonoMemoryPool<CoinView> { }

  [Inject] private readonly Pool pool;

  public void Play(Vector3 parTargetPosition)
  {
    transform.DOMove(parTargetPosition, 0.5f)
      .SetEase(Ease.OutQuad)
      .OnComplete(() => pool.Despawn(this));
  }
}