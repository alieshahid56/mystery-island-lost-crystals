using UnityEngine;
using UnityEngine.Events;

public class CrystalCollector : MonoBehaviour
{
    public int totalCrystals;
    public UnityEvent<int> onCrystalCollected;

    public void Collect(int amount)
    {
        totalCrystals += amount;
        Debug.Log($"Crystals collected: {totalCrystals}");
        onCrystalCollected?.Invoke(totalCrystals);
    }
}
