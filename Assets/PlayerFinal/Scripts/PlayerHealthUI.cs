using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Image[] healthIcons;
    [SerializeField] private Sprite fullMaskSprite;
    [SerializeField] private Sprite emptyMaskSprite;

    private void Update()
    {
        UpdateHealthDisplay();
    }

    private void UpdateHealthDisplay()
    {
        if (playerHealth == null || healthIcons == null || healthIcons.Length == 0)
            return;

        float currentHealth = playerHealth.CurrentHealth;
        float damagePerHit = playerHealth.DamagePerHit;

        int activeMasksCount = Mathf.CeilToInt(currentHealth / damagePerHit);

        for (int i = 0; i < healthIcons.Length; i++)
        {
            if (healthIcons[i] != null)
            {
                if (i < activeMasksCount)
                {
                    healthIcons[i].sprite = fullMaskSprite;
                    healthIcons[i].gameObject.SetActive(true);
                }
                else
                {
                    if (emptyMaskSprite != null)
                    {
                        healthIcons[i].sprite = emptyMaskSprite;
                        healthIcons[i].gameObject.SetActive(true);
                    }
                    else
                    {
                        healthIcons[i].gameObject.SetActive(false);
                    }
                }
            }
        }
    }
}