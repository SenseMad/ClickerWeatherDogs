using System;

[Serializable]
public class WeatherApiResponse
{
  public Properties properties;

  [Serializable]
  public class Properties
  {
    public Period[] periods;
  }

  [Serializable]
  public class Period
  {
    public string name;
    public int temperature;
    public string temperatureUnit;
    public string icon;
  }
}