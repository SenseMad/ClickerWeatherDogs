using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Popup : MonoBehaviour
{
  [SerializeField] private TextMeshProUGUI _titleText;
  [SerializeField] private TextMeshProUGUI _descriptionText;
  [SerializeField] private RectTransform _content;
  [SerializeField] private Button _closeButton;

  private void Start()
  {
    _closeButton.onClick.AddListener(Hide);
  }

  private void OnDestroy()
  {
    _closeButton.onClick.RemoveListener(Hide);
  }

  public void Show(string parTitle, string parDescription)
  {
    _titleText.text = parTitle;
    _descriptionText.text = parDescription;

    LayoutRebuilder.ForceRebuildLayoutImmediate(_content);
    gameObject.SetActive(true);
  }

  public void Hide()
  {
    gameObject.SetActive(false);
  }
}