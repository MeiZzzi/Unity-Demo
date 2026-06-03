using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[ExecuteInEditMode]
public class ContentItem : MonoBehaviour
{
    [Header("引用UI")]
    public Text nameText;
    public Text contentText;
    public Button lastBtn;
    public Button nextBtn;
    public CanvasGroup canvasGroup;
    [Header("实际内容")]
    public string itemName;
    public List<string> contentList;
    public int defaultIndex;
    private int currentIndex;

    public UnityEvent OnValueChanged;

    private void Awake()
    {
        lastBtn?.onClick.AddListener(PreviousOption);
        nextBtn?.onClick.AddListener(NextOption);
        currentIndex = PlayerPrefs.GetInt(itemName, defaultIndex);
        contentText.text = contentList[currentIndex];
    }
    private void OnDestroy()
    {
        PlayerPrefs.SetInt(itemName,currentIndex);
    }
    private void PreviousOption()
    {
        currentIndex--;
        if (currentIndex < 0)
        {
            currentIndex = contentList.Count - 1;
        }
        contentText.text = contentList[currentIndex];
        OnValueChanged?.Invoke();
    }
    private void NextOption()
    {
        currentIndex++;
        if (currentIndex >= contentList.Count)
        {
            currentIndex = 0;
        }
        contentText.text = contentList[currentIndex];
        OnValueChanged?.Invoke();
    }
    public string GetCurrentContent()
    {
        return contentList[currentIndex];
    }
    private void OnValidate()
    {
        if (contentList != null && contentList.Count > 0)
        {
            defaultIndex = Mathf.Clamp(defaultIndex, 0, contentList.Count - 1);
            contentText.text = contentList[defaultIndex];
        }
        if (string.IsNullOrEmpty(itemName))
        {
            if (nameText != null)
            {
                itemName = nameText.text;
            }
        }
        else
        {
            nameText.text = itemName;
        }
    }

    public void SetInteractable(bool value)
    {
        canvasGroup.interactable = value;
    }
    public void RestoreDefault()
    {
        currentIndex = defaultIndex;
        contentText.text = contentList[defaultIndex];
        OnValueChanged?.Invoke();
    }
}