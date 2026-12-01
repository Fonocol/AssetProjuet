using UnityEngine;
using TMPro;

public class Counter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI counterText;
    private int currentValue = 0;
    private int maxValue = 1;

    public void SetCounter(int max)
    {
        currentValue = 0;
        maxValue = max;
        UpdateText();
    }

    public void AddValue(int valueToAdd)
    {
        currentValue += valueToAdd;
        UpdateText();
    }

    private void UpdateText()
    {
        if (counterText != null)
            counterText.text = $"{currentValue}/{maxValue}";
    }
}