using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class WeatherUIManager : MonoBehaviour
{
  [SerializeField] private TextMeshProUGUI _weatherText;
  [SerializeField] private Image _weatherIcon;

  [Inject] private readonly WeatherController controller;

  private void OnEnable()
  {
    controller.OnWeatherUpdated += UpdateWeather;
    controller.StartUpdating();
  }

  private void OnDisable()
  {
    if (controller != null)
    {
      controller.OnWeatherUpdated -= UpdateWeather;
      controller.StopUpdating();
    }
  }

  private void UpdateWeather(string parInfo, Sprite parIcon)
  {
    _weatherText.text = parInfo;

    if (_weatherIcon != null)
      _weatherIcon.sprite = parIcon;
  }
}