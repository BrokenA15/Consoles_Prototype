using UnityEngine;

public class Chest2 : MonoBehaviour
{
    [Header("Tipo de Loot")]
    public LootTable lootTable;
    public Transform dropSpawnPoint;

    [Header("Visuales")]
    public Sprite openChestSprite;

    private SpriteRenderer spriteRenderer;
    private bool isOpened = false;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !isOpened)
        {
            OpenChest();
        }
    }

    public void OpenChest()
    {
        isOpened = true;

        if (openChestSprite != null && spriteRenderer != null)
        {
            spriteRenderer.sprite = openChestSprite;
        }

        if (lootTable != null)
        {
            LootEntry selectedDrop = lootTable.GetRandomEntry();

            if (selectedDrop != null)
            {
                Vector3 spawnPos = dropSpawnPoint != null ? dropSpawnPoint.position : transform.position;
                GameObject spawnedItem = null;

                // OPCIÓN A: Es un Arma (ScriptableObject)
                if (selectedDrop.weaponData != null && selectedDrop.weaponData.itemDropPrefab != null)
                {
                    spawnedItem = Instantiate(selectedDrop.weaponData.itemDropPrefab, spawnPos, Quaternion.identity);

                    ItemPickup2 pickup = spawnedItem.GetComponent<ItemPickup2>();
                    if (pickup != null)
                    {
                        pickup.Setup(selectedDrop.weaponData);
                    }
                }
                // OPCIÓN B: Es un GameObject directo (Poción, Monedas, etc.)
                else if (selectedDrop.gameObjectPrefab != null)
                {
                    spawnedItem = Instantiate(selectedDrop.gameObjectPrefab, spawnPos, Quaternion.identity);
                }

                // Aplicar impulso físico de caída al ítem generado
                if (spawnedItem != null)
                {
                    Rigidbody2D rb = spawnedItem.GetComponent<Rigidbody2D>();
                    if (rb != null)
                    {
                        Vector2 randomDropDirection = new Vector2(Random.Range(-1f, 1f), 1.5f).normalized;
                        rb.AddForce(randomDropDirection * 3f, ForceMode2D.Impulse);
                    }
                }
            }
        }
    }
}