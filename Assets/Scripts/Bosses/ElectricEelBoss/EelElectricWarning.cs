using UnityEngine;

public class EelElectricWarning : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer warningRenderer;
    [SerializeField] private GameObject damageArea;
    [SerializeField] private GameObject lightObject;

    private void Awake()
    {
        SetWarningVisible(false);
        SetDamageActive(false);
        SetLightActive(false);
    }

    public void ShowWarning()
    {
        
        SetWarningVisible(true);
        SetDamageActive(false);
        SetLightActive(true);
    }

    public void ActivateDamage()
    {
        SetWarningVisible(false);
        SetDamageActive(true);
        SetLightActive(true);
    }

    public void Hide()
    {
        SetDamageActive(false);
        SetWarningVisible(false);
        SetLightActive(false);
    }

    private void SetWarningVisible(bool visible)
    {
        if (warningRenderer != null)
        {
            warningRenderer.enabled = visible;
        }
    }
    
    private void SetDamageActive(bool active)
    {
        if (damageArea != null)
        {
            damageArea.SetActive(active);
        }
    }
    
    private void SetLightActive(bool active)
    {
        if (lightObject != null)
        {
            lightObject.SetActive(active);
        }
    }
}
