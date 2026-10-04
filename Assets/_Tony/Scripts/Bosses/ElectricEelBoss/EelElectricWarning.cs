using UnityEngine;

public class EelElectricWarning : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer warningRenderer;
    [SerializeField] private GameObject damageArea;

    private void Awake()
    {
        SetWarningVisible(false);
        SetDamageActive(false);
    }

    public void ShowWarning()
    {
        
        SetWarningVisible(true);
        SetDamageActive(false);
    }

    public void ActivateDamage()
    {
        SetWarningVisible(false);
        SetDamageActive(true);
    }

    public void Hide()
    {
        SetDamageActive(false);
        SetWarningVisible(false);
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
}
