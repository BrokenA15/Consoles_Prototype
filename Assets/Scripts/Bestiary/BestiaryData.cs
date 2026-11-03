using UnityEngine;

public enum BestiaryCategory
{
    Creature,
    Weapon,
    Ability
}

[CreateAssetMenu(
    fileName = "BestiaryEntry",
    menuName = "Bestiary/Entry"
)]
public class BestiaryData : ScriptableObject
{ 
    [Header("Identification")]
    [SerializeField] private string entryID;
    [SerializeField] private BestiaryCategory category;

    [Header("Creature Information")]
    [SerializeField] private string titleLocalizationKey;
    [SerializeField] private Sprite icon;

    [Header("Weapon Reference")]
    [SerializeField] private WeaponData weaponData;

    [Header("Ability Reference")]
    [SerializeField] private HabilidadSO abilityData;

    [Header("Description")]
    [SerializeField] private string descriptionLocalizationKey;

    public string EntryID => entryID;
    public BestiaryCategory Category => category;

    public WeaponData Weapon => weaponData;
    public HabilidadSO Ability => abilityData;

    public string DescriptionLocalizationKey =>
        descriptionLocalizationKey;

    public string TitleLocalizationKey
    {
        get
        {
            if (category == BestiaryCategory.Weapon &&
                weaponData != null)
            {
                return weaponData.localizationKey;
            }

            if (category == BestiaryCategory.Ability &&
                abilityData != null)
            {
                return abilityData.LocalizationAbilityKey;
            }

            return titleLocalizationKey;
        }
    }

    public string FallbackTitle
    {
        get
        {
            if (category == BestiaryCategory.Weapon &&
                weaponData != null)
            {
                return weaponData.weaponName;
            }

            if (category == BestiaryCategory.Ability &&
                abilityData != null)
            {
                return abilityData.nombreHabilidad;
            }

            return name;
        }
    }

    public Sprite Icon
    {
        get
        {
            if (category == BestiaryCategory.Weapon && weaponData != null)
            {
                return weaponData.weaponIcon;
            }

            if (category == BestiaryCategory.Ability && abilityData != null)
            {
                return abilityData.abilityIcon;
            }

            return icon;
        }
    }

    private void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(entryID))
        {
            Debug.LogWarning(
                $"El bestiary entry '{name}' no tiene ID.",
                this);
        }

        if (category == BestiaryCategory.Weapon &&
            weaponData == null)
        {
            Debug.LogWarning(
                $"El bestiary entry '{name}' no tiene WeaponData.",
                this);
        }

        if (category == BestiaryCategory.Ability &&
            abilityData == null)
        {
            Debug.LogWarning(
                $"El bestiary entry '{name}' no tiene HabilidadSO.",
                this);
        }
    }
}
