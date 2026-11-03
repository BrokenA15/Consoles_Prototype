using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class BestiaryItemUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image entryIcon;
    [SerializeField] private TMP_Text entryName;
    [SerializeField] private TMP_Text entryDescription;
    [SerializeField] private GameObject lockedPanel;

    [Header("Unknown Appearance")]
    [SerializeField] private Sprite unknownIcon;
    [SerializeField] private string unknownTitleKey =
        "BESTIARY_UNKNOWN_TITLE";
    [SerializeField] private string unknownDescriptionKey =
        "BESTIARY_UNKNOWN_DESC";

    private BestiaryData _currentEntry;
    private Color _originalIconColor = Color.white;

    private void Awake()
    {
        if (entryIcon != null)
            _originalIconColor = entryIcon.color;
    }

    private void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;

        SubscribeToManager();
        Refresh();
    }

    private void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;

        if (BestiaryManager.Instance != null)
        {
            BestiaryManager.Instance.OnBestiaryChanged -= Refresh;
        }
    }

    public void Setup(BestiaryData data)
    {
        _currentEntry = data;
        SubscribeToManager();
        Refresh();
    }

    private void SubscribeToManager()
    {
        if (BestiaryManager.Instance == null)
            return;

        BestiaryManager.Instance.OnBestiaryChanged -= Refresh;
        BestiaryManager.Instance.OnBestiaryChanged += Refresh;
    }

    private void OnLocaleChanged(Locale locale)
    {
        Refresh();
    }

    public void Refresh()
    {
        if (_currentEntry == null)
            return;

        bool discovered =
            BestiaryManager.Instance != null &&
            BestiaryManager.Instance.IsDiscovered(_currentEntry);

        RefreshIcon(discovered);
        RefreshTexts(discovered);

        if (lockedPanel != null)
            lockedPanel.SetActive(!discovered);
    }

    private void RefreshIcon(bool discovered)
    {
        if (entryIcon == null)
            return;

        entryIcon.sprite = !discovered && unknownIcon != null
            ? unknownIcon : _currentEntry.Icon;

        entryIcon.color =
            !discovered && unknownIcon == null
                ? Color.black : _originalIconColor;
    }

    private void RefreshTexts(bool discovered)
    {
        if (discovered)
        {
            if (entryName != null)
            {
                entryName.text = GetLocalizedText(
                    _currentEntry.TitleLocalizationKey,
                    _currentEntry.FallbackTitle);
            }

            if (entryDescription != null)
            {
                entryDescription.text = GetLocalizedText(
                    _currentEntry.DescriptionLocalizationKey, "");
            }
        }
        else
        {
            if (entryName != null)
            {
                entryName.text = GetLocalizedText(
                    unknownTitleKey, "????");
            }

            if (entryDescription != null)
            {
                entryDescription.text = GetLocalizedText(
                    unknownDescriptionKey, "????");
            }
        }
    }

    private string GetLocalizedText(string key, string fallback)
    {
        if (string.IsNullOrWhiteSpace(key))
            return fallback;

        string localizedText =
            LocalizationSettings.StringDatabase.GetLocalizedString(
                "Languages", key);

        return string.IsNullOrEmpty(localizedText)
            ? fallback : localizedText;
    }
}
