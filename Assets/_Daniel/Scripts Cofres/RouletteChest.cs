using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RouletteChest : MonoBehaviour
{
    public LootTable chestLootTable;
    public SpriteRenderer chestSpriteRenderer;
    public Sprite openChestSprite;
    public Transform winningDropSpawnPoint;

    public RectTransform rouletteItemsContainer;
    public GameObject rouletteItemUiPrefab;
    public AnimationCurve spinSpeedEasingCurve;

    public float spinDurationInSeconds = 4f;
    public float uiItemWidth = 150f;
    public int totalItemsToGenerateInRoulette = 20;
    public int winningItemIndexOffset = 3;

    private bool hasBeenOpened;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !hasBeenOpened)
        {
            Debug.Log("Trigger entered by Player. Opening chest...");
            TryOpenChest();
        }
    }

    public void TryOpenChest()
    {
        hasBeenOpened = true;

        if (openChestSprite != null && chestSpriteRenderer != null)
        {
            chestSpriteRenderer.sprite = openChestSprite;
        }

        Debug.Log("Starting spin coroutine...");
        StartCoroutine(ExecuteRouletteSpinAnimation());
    }

    private IEnumerator ExecuteRouletteSpinAnimation()
    {
        Debug.Log("Coroutine started. Validating LootTable...");
        if (chestLootTable == null) yield break;

        LootEntry winningLoot = chestLootTable.GetRandomEntry();
        InitializeRouletteSequence(winningLoot);

        float targetHorizontalPosition = -((totalItemsToGenerateInRoulette - winningItemIndexOffset) * uiItemWidth);
        float elapsedTime = 0f;
        Vector2 initialContainerPosition = rouletteItemsContainer.anchoredPosition;
        Vector2 targetContainerPosition = new Vector2(targetHorizontalPosition, initialContainerPosition.y);

        int infiniteLoopGuard = 0;
        float safeSpinDuration = Mathf.Max(0.1f, spinDurationInSeconds);

        Debug.Log("Starting UI movement loop...");
        while (elapsedTime < safeSpinDuration)
        {
            infiniteLoopGuard++;
            if (infiniteLoopGuard > 10000)
            {
                Debug.LogError("Emergency Break: Infinite loop detected without frame advancement.");
                break;
            }

            elapsedTime += Time.unscaledDeltaTime;
            float animationProgress = elapsedTime / safeSpinDuration;

            float easedProgress = animationProgress;
            if (spinSpeedEasingCurve != null && spinSpeedEasingCurve.length > 0)
            {
                easedProgress = spinSpeedEasingCurve.Evaluate(animationProgress);
            }

            rouletteItemsContainer.anchoredPosition = Vector2.Lerp(initialContainerPosition, targetContainerPosition, easedProgress);

            yield return null;
        }

        Debug.Log("Loop finished. Spawning winning item...");
        rouletteItemsContainer.anchoredPosition = targetContainerPosition;
        SpawnWinningItem(winningLoot);
    }

    private void InitializeRouletteSequence(LootEntry winningLoot)
    {
        for (int i = 0; i < totalItemsToGenerateInRoulette; i++)
        {
            LootEntry randomEntry = chestLootTable.GetRandomEntry();

            if (i == totalItemsToGenerateInRoulette - winningItemIndexOffset)
            {
                randomEntry = winningLoot;
            }

            CreateRouletteUiItem(randomEntry, i);
        }
    }

    private void CreateRouletteUiItem(LootEntry lootEntry, int itemIndex)
    {
        if (rouletteItemUiPrefab == null) return;

        GameObject instantiatedUiItem = Instantiate(rouletteItemUiPrefab, rouletteItemsContainer);
        RectTransform itemRectTransform = instantiatedUiItem.GetComponent<RectTransform>();

        if (itemRectTransform != null)
        {
            itemRectTransform.anchoredPosition = new Vector2(itemIndex * uiItemWidth, 0f);
        }

        UpdateUiItemAppearance(instantiatedUiItem, lootEntry);
    }

    private void UpdateUiItemAppearance(GameObject uiItem, LootEntry lootEntry)
    {
        Image itemIconImage = uiItem.GetComponent<Image>();

        if (itemIconImage != null && lootEntry != null)
        {
            if (lootEntry.weaponData != null && lootEntry.weaponData.itemDropPrefab != null)
            {
                SpriteRenderer prefabSpriteRenderer = lootEntry.weaponData.itemDropPrefab.GetComponent<SpriteRenderer>();
                if (prefabSpriteRenderer != null)
                {
                    itemIconImage.sprite = prefabSpriteRenderer.sprite;
                }
            }
            else if (lootEntry.gameObjectPrefab != null)
            {
                SpriteRenderer prefabSpriteRenderer = lootEntry.gameObjectPrefab.GetComponent<SpriteRenderer>();
                if (prefabSpriteRenderer != null)
                {
                    itemIconImage.sprite = prefabSpriteRenderer.sprite;
                }
            }
        }
    }

    private void SpawnWinningItem(LootEntry winningLoot)
    {
        if (winningLoot == null) return;

        Vector3 spawnPosition = winningDropSpawnPoint != null ? winningDropSpawnPoint.position : transform.position;
        GameObject spawnedItem = null;

        if (winningLoot.weaponData != null && winningLoot.weaponData.itemDropPrefab != null)
        {
            spawnedItem = Instantiate(winningLoot.weaponData.itemDropPrefab, spawnPosition, Quaternion.identity);
            ItemPickup itemPickupComponent = spawnedItem.GetComponent<ItemPickup>();

            if (itemPickupComponent != null)
            {
                itemPickupComponent.Setup(winningLoot.weaponData);
            }
        }
        else if (winningLoot.gameObjectPrefab != null)
        {
            spawnedItem = Instantiate(winningLoot.gameObjectPrefab, spawnPosition, Quaternion.identity);
        }

        ApplyDropPhysicsToSpawnedItem(spawnedItem);
    }

    private void ApplyDropPhysicsToSpawnedItem(GameObject spawnedItem)
    {
        if (spawnedItem == null) return;

        Rigidbody2D itemRigidbody = spawnedItem.GetComponent<Rigidbody2D>();
        if (itemRigidbody != null)
        {
            Vector2 randomDropDirection = new Vector2(Random.Range(-1f, 1f), 1.5f).normalized;
            itemRigidbody.AddForce(randomDropDirection * 3f, ForceMode2D.Impulse);
        }
    }
}