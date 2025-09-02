using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using Zenject;

public class DogsController : MonoBehaviour
{
  private const string BREEDS_URL = "https://api.thedogapi.com/v1/breeds";
  private const string BREEDS_DETAILS_URL = "https://api.thedogapi.com/v1/breeds/{0}";

  [Inject] private readonly IRequestQueue queue;

  public event Action<List<DogBreed>> OnBreedsLoaded;
  public event Action<DogBreedDetails> OnBreedDetailsLoaded;

  public event Action OnLoading;
  public event Action OnLoadingComplete;

  public void LoadBreeds()
  {
    OnLoading?.Invoke();
    queue.Enqueue(LoadBreedsCoroutine());
  }  

  public void LoadBreedInfo(int parBreedId)
  {
    queue.Enqueue(LoadBreedDetailsCoroutine(parBreedId));
  }

  private IEnumerator LoadBreedsCoroutine()
  {
    using UnityWebRequest request = UnityWebRequest.Get(BREEDS_URL);
    yield return request.SendWebRequest();

    if (request.result == UnityWebRequest.Result.Success)
    {
      var json = request.downloadHandler.text;
      var breeds = JsonUtility.FromJson<DogBreedsList>("{\"breeds\":" + json + "}");
      OnBreedsLoaded?.Invoke(breeds.breeds.GetRange(0, Math.Min(10, breeds.breeds.Count)));
    }
    else
    {
      Debug.LogError("Failed to load breeds");
      OnBreedsLoaded?.Invoke(new List<DogBreed>());
    }

    OnLoadingComplete?.Invoke();
  }

  private IEnumerator LoadBreedDetailsCoroutine(int parBreedId)
  {
    string url = string.Format(BREEDS_DETAILS_URL, parBreedId);
    using UnityWebRequest request = UnityWebRequest.Get(url);
    yield return request.SendWebRequest();

    if (request.result == UnityWebRequest.Result.Success)
    {
      var json = request.downloadHandler.text;
      var details = JsonUtility.FromJson<DogBreedDetails>(json);
      OnBreedDetailsLoaded?.Invoke(details);
    }
    else
    {
      Debug.LogError("Failed to load breed details");
      OnBreedDetailsLoaded?.Invoke(null);
    }

    OnLoadingComplete?.Invoke();
  }
}

[Serializable]
public class DogBreedsList
{
  public List<DogBreed> breeds;
}

[Serializable]
public class DogBreed
{
  public int id;
  public string name;
}

[Serializable]
public class DogBreedDetails
{
  public int id;
  public string name;
  public string bred_for;
  public string breed_group;
  public string life_span;
  public string temperament;
}