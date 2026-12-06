using System;
using TMPro;
using UnityEngine;

// Ana menüde Oyna butonunun altındaki güçlendirici sayıları; kalıcı envanteri (BoosterInventory) gösterir.
public class BoosterInventoryView : MonoBehaviour
{
    [Serializable]
    private class Entry
    {
        public PowerUpDefinition booster;
        public TMP_Text count;
    }

    [SerializeField] private Entry[] entries;

    private void OnEnable()
    {
        BoosterInventory.Changed += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        BoosterInventory.Changed -= Refresh;
    }

    private void Refresh()
    {
        foreach (Entry entry in entries) entry.count.text = BoosterInventory.Get(entry.booster).ToString();
    }
}
