using UnityEngine;
using TMPro;

public class BestiaryMenuUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform content;
    [SerializeField] private BestiaryItemUI itemPrefab;
    [SerializeField] private TMP_Text progressText;

    private BestiaryCategory? _categoryFilter;

    private void OnEnable()
    {
        if (BestiaryManager.Instance != null)
            BestiaryManager.Instance.OnBestiaryChanged += Refresh;

        Refresh();
    }

    private void OnDisable()
    {
        if (BestiaryManager.Instance != null)
            BestiaryManager.Instance.OnBestiaryChanged -= Refresh;
    }

    public void ShowAll()
    {
        _categoryFilter = null;
        Refresh();
    }

    public void ShowCreatures()
    {
        _categoryFilter = BestiaryCategory.Creature;
        Refresh();
    }

    public void ShowWeapons()
    {
        _categoryFilter = BestiaryCategory.Weapon;
        Refresh();
    }

    public void ShowAbilities()
    {
        _categoryFilter = BestiaryCategory.Ability;
        Refresh();
    }

    public void Refresh()
    {
        if (content == null || itemPrefab == null ||
            BestiaryManager.Instance == null)
        {
            return;
        }

        foreach (Transform child in content)
            Destroy(child.gameObject);

        var entries = BestiaryManager.Instance.Entries;

        foreach (BestiaryData entry in entries)
        {
            if (entry == null)
                continue;

            if (_categoryFilter.HasValue && entry.Category != _categoryFilter.Value)
            {
                continue;
            }

            BestiaryItemUI item = Instantiate(
                itemPrefab, content);

            item.Setup(entry);
        }

        if (progressText != null)
        {
            progressText.text = $"{BestiaryManager.Instance.GetDiscoveredCount()} / {entries.Count}";
        }
    }
}
