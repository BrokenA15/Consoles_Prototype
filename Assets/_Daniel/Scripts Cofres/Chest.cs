using UnityEngine;

public class Chest : MonoBehaviour
{
    [Header("Configuración de Loot")]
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

    // Al colisionar con el jugador (asegúrate de que el jugador tenga el Tag "Player")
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

        if (openChestSprite != null)
        {
            spriteRenderer.sprite = openChestSprite;
        }

        if (lootTable != null)
        {
            WeaponData selectedWeapon = lootTable.GetRandomWeapon();

            if (selectedWeapon != null && selectedWeapon.itemDropPrefab != null)
            {
                Vector3 spawnPos = dropSpawnPoint != null ? dropSpawnPoint.position : transform.position;
                GameObject spawnedItem = Instantiate(selectedWeapon.itemDropPrefab, spawnPos, Quaternion.identity);

                // --- LÍNEAS NUEVAS ---
                // Le pasamos la información del arma al script del ítem tirado en el suelo
                ItemPickup pickup = spawnedItem.GetComponent<ItemPickup>();
                if (pickup != null)
                {
                    pickup.Setup(selectedWeapon);
                }
                // ---------------------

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