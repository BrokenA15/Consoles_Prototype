using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class Languages : MonoBehaviour
{
   [System.Serializable]
   public struct LanguageButton
   {
      public Button button;
      public Locale locale;
   }
   
   public LanguageButton[] languageButtons;
   
   IEnumerator Start()
   {
      yield return LocalizationSettings.InitializationOperation;

      LoadSavedLanguage();
      foreach (var langBtn in languageButtons)
      {
         langBtn.button.onClick.AddListener(() => ChangeLanguage(langBtn.locale));
      }
   }

   void LoadSavedLanguage()
   {
      string savedLangCode = PlayerPrefs.GetString("SelectedLanguage", "");

      if (!string.IsNullOrEmpty(savedLangCode))
      {
         Locale savedLocale = LocalizationSettings.AvailableLocales.GetLocale(
            new LocaleIdentifier(savedLangCode));
         if (savedLocale != null)
         {
            LocalizationSettings.SelectedLocale = savedLocale;
            return;
         }
      }
      
      Locale deviceLocale = LocalizationSettings.AvailableLocales.GetLocale(
        Application.systemLanguage);
      if (deviceLocale != null)
      {
         LocalizationSettings.SelectedLocale = deviceLocale;
      }
      else
      {
         LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[0];
      }
   }

   void ChangeLanguage(Locale targetLocale)
   {
      LocalizationSettings.SelectedLocale = targetLocale;
      PlayerPrefs.SetString("SelectedLanguage", targetLocale.Identifier.Code);
      PlayerPrefs.Save();
   }
}
