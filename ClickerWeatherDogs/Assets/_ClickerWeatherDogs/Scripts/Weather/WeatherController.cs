using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using Zenject;

public class WeatherController : MonoBehaviour
{
  private const string WEATHER_URL = "https://api.weather.gov/gridpoints/TOP/32,81/forecast";
  
  [Inject] private readonly IRequestQueue queue;

  public event Action<string, Sprite> OnWeatherUpdated;

  private Coroutine repeating;

  public void StartUpdating()
  {
    repeating ??= StartCoroutine(RepeatRequest());
  }

  public void StopUpdating()
  {
    if (repeating != null)
    {
      StopCoroutine(repeating);
      repeating = null;
    }

    queue.CancelCurrent();
    queue.Clear();
  }

  private IEnumerator RepeatRequest()
  {
    var wait = new WaitForSeconds(5f);

    while (true)
    {
      queue.Enqueue(GetWeather());
      yield return wait;
    }
  }

  private IEnumerator GetWeather()
  {
    using UnityWebRequest request = UnityWebRequest.Get(WEATHER_URL);
    yield return request.SendWebRequest();

    if (request.result != UnityWebRequest.Result.Success)
    {
      OnWeatherUpdated?.Invoke("Request error", null);
      yield break;
    }

    WeatherApiResponse data = null;
    try
    {
      data = JsonUtility.FromJson<WeatherApiResponse>(request.downloadHandler.text);
    }
    catch (Exception e)
    {
      Debug.LogError(e);
      OnWeatherUpdated?.Invoke("Parsing error", null);
      yield break;
    }

    if (data?.properties?.periods != null && data.properties.periods.Length > 0)
    {
      var today = data.properties.periods[0];
      string text = $"{today.name} - {today.temperature}{today.temperatureUnit}";
      string iconUrl = today.icon;

      Sprite iconSprite = null;
      if (!string.IsNullOrEmpty(iconUrl))
      {
        using UnityWebRequest textureRequest = UnityWebRequestTexture.GetTexture(iconUrl);
        yield return textureRequest.SendWebRequest();

        if (textureRequest.result == UnityWebRequest.Result.Success)
        {
          Texture2D texture = DownloadHandlerTexture.GetContent(textureRequest);
          iconSprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.one * 0.5f);
        }
      }

      OnWeatherUpdated?.Invoke(text, iconSprite);
    }
    else
    {
      OnWeatherUpdated?.Invoke("No data", null);
    }
  }
}