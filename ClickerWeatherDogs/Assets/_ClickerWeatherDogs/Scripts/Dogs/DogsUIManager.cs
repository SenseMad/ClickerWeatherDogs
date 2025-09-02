using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class DogsUIManager : MonoBehaviour
{
  [SerializeField] private Transform _breedListParent;
  [SerializeField] private BreedButton _breedButtonPrefab;
  [SerializeField] private GameObject _loaderObject;
  [SerializeField] private Popup _popup;

  [Inject] private readonly DogsController controller;

  private BreedButton activeButton;

  private Tween loadingTween;

  private void OnEnable()
  {
    controller.OnBreedsLoaded += ShowBreeds;
    controller.OnBreedDetailsLoaded += ShowBreedDetails;
    controller.OnLoading += ShowLoader;
    controller.OnLoadingComplete += HideLoader;

    controller.LoadBreeds();
  }

  private void OnDisable()
  {
    controller.OnBreedsLoaded -= ShowBreeds;
    controller.OnBreedDetailsLoaded -= ShowBreedDetails;
    controller.OnLoading -= ShowLoader;
    controller.OnLoadingComplete -= HideLoader;
  }

  private void ShowLoader()
  {
    if (activeButton == null)
    {
      if (_loaderObject != null)
      {
        _loaderObject.SetActive(true);

        loadingTween = _loaderObject.transform
            .DORotate(new Vector3(0, 0, -360f), 1f, RotateMode.FastBeyond360)
            .SetEase(Ease.Linear)
            .SetLoops(-1);
      }
    }
    else
    {
      activeButton.SetLoading(true);
    }
  }

  private void HideLoader()
  {
    if (activeButton == null)
    {
      if (_loaderObject != null)
      {
        KillLoadingTween();
        _loaderObject.SetActive(false);
      }
    }
    else
    {
      activeButton.SetLoading(false);
      activeButton = null;
    }
  }

  private void ShowBreeds(List<DogBreed> parBreeds)
  {
    foreach (Transform child in _breedListParent)
      Destroy(child.gameObject);

    foreach (var breed in parBreeds)
    {
      var button = Instantiate(_breedButtonPrefab, _breedListParent);
      button.SetData(breed);
      button.OnClicked += HandleBreedClicked;
    }
  }

  private void HandleBreedClicked(BreedButton parButton, DogBreed parBreed)
  {
    activeButton = parButton;
    activeButton.SetLoading(true);

    controller.LoadBreedInfo(parBreed.id);
  }

  private void ShowBreedDetails(DogBreedDetails parDetails)
  {
    if (parDetails == null)
      return;

    string description = $"Группа: {parDetails.breed_group}\n\n" +
                         $"Назначение: {parDetails.bred_for}\n\n" +
                         $"Характер: {parDetails.temperament}\n\n" +
                         $"Живет: {parDetails.life_span}";

    _popup.Show(parDetails.name, description);
  }


  private void KillLoadingTween()
  {
    if (loadingTween != null && loadingTween.IsActive())
    {
      loadingTween.Kill();
      loadingTween = null;
      if (_loaderObject != null)
        _loaderObject.transform.rotation = Quaternion.identity;
    }
  }
}