using UnityEngine;
using UnityEngine.UI;

public class TabController : MonoBehaviour
{
  [SerializeField] private GameObject[] _tabs;

  [Header("Buttons")]
  [SerializeField] private Button _clickerButton;
  [SerializeField] private Button _weatherButton;
  [SerializeField] private Button _dogsButton;

  private void Start()
  {
    _clickerButton.onClick.AddListener(() => ShowTab(0));
    _weatherButton.onClick.AddListener(() => ShowTab(1));
    _dogsButton.onClick.AddListener(() => ShowTab(2));
  }

  private void OnDestroy()
  {
    _clickerButton.onClick.RemoveListener(() => ShowTab(0));
    _weatherButton.onClick.RemoveListener(() => ShowTab(1));
    _dogsButton.onClick.RemoveListener(() => ShowTab(2));
  }

  public void ShowTab(int parIndex)
  {
	for (int i = 0; i < _tabs.Length; i++)
      _tabs[i].SetActive(i == parIndex);
  }
}