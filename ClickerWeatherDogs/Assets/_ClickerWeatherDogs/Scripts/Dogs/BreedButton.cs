using DG.Tweening;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BreedButton : MonoBehaviour
{
  [SerializeField] private GameObject _loadingObject;

  private DogBreed data;

  private Button button;
  private TextMeshProUGUI text;
  
  private Tween loadingTween;

  public event Action<BreedButton, DogBreed> OnClicked;

  private void Awake()
  {
    button = GetComponent<Button>();
    text = GetComponentInChildren<TextMeshProUGUI>();
  }

  public void SetData(DogBreed parData)
  {
    data = parData;

    text.text = $"{parData.id} - {parData.name}";
    _loadingObject.SetActive(false);

    button.onClick.AddListener(() => OnClicked?.Invoke(this, data));
  }

  public void SetLoading(bool parState)
  {
    if (parState)
    {
      _loadingObject.SetActive(true);

      loadingTween = _loadingObject.transform
          .DORotate(new Vector3(0, 0, -360f), 1f, RotateMode.FastBeyond360)
          .SetEase(Ease.Linear)
          .SetLoops(-1);
    }
    else
    {
      loadingTween?.Kill();
      _loadingObject.transform.rotation = Quaternion.identity;

      _loadingObject.SetActive(false);
    }
  }
}