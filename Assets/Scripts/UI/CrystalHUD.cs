using TMPro;
using UnityEngine;

public class CrystalHUD : MonoBehaviour
{
    [SerializeField] private TMP_Text countText;
    [SerializeField] private string prefix = "Crystals: ";

    private void Awake()
    {
        if (countText == null)
        {
            countText = GetComponent<TMP_Text>();
        }
        UpdateCount(0);
    }

    public void UpdateCount(int totalCrystals)
    {
        if (countText != null)
        {
            countText.text = $"{prefix}{totalCrystals}";
        }
    }
}
