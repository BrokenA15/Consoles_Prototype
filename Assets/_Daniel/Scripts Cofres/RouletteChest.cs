using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RouletteChest : MonoBehaviour
{
    public LootTable chestLootTable;
    public SpriteRenderer chestSpriteRenderer;
    public Sprite openChestSprite;
    public Transform winningDropSpawnPoint;
    
    public GameObject rouletteUiWindow;
    public RectTransform rouletteItemsContainer;
    public GameObject rouletteItemUiPrefab;
    public AnimationCurve spinSpeedEasingCurve;
    
    public GameObject decisionUiContainer;
    public Button keepWeaponButton;
    public Button discardWeaponButton;
    
    public Image winningWeaponIconDisplay;
    public TMP_Text winningWeaponNameText;

    public float spinDurationInSeconds = 4f;
    public float uiItemWidth = 150f;
    public int totalItemsToGenerateInRoulette = 20;
    public int winningItemIndexOffset = 3;

    private bool hasBeenOpened;
    private LootEntry generatedWinningLoot;

    private void Start()
    {
        if (rouletteUiWindow != null)
        {
            rouletteUiWindow.SetActive(false);
        }
        if (decisionUiContainer != null)
        {
            decisionUiContainer.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !hasBeenOpened)
        {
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

        PrepareUiForSpinSequence();
        StartCoroutine(ExecuteRouletteSpinAnimation());
    }

    private void PrepareUiForSpinSequence()
    {
        rouletteUiWindow.SetActive(true);
        decisionUiContainer.SetActive(false);
        
        keepWeaponButton.onClick.RemoveAllListeners();
        discardWeaponButton.onClick.RemoveAllListeners();

        foreach (Transform child in rouletteItemsContainer)
        {
            Destroy(child.gameObject);
        }

        rouletteItemsContainer.anchoredPosition = new Vector2(0f, rouletteItemsContainer.anchoredPosition.y);
    }

    private IEnumerator ExecuteRouletteSpinAnimation()
    {
        if (chestLootTable == null) yield break;

        generatedWinningLoot = chestLootTable.GetRandomEntry();
        InitializeRouletteSequence(generatedWinningLoot);

        // SOLUCIÓN MATEMÁTICA: 
        // Forzamos el offset calculando exactamente el ancho de 2 armas (150 * 2 = 300 px)
        // Esto evita que el Inspector de Unity ponga el valor en 0 y arruine el centro.
        float foolproofCenterOffset = uiItemWidth * 2f; 
        
        float targetHorizontalPosition = -((totalItemsToGenerateInRoulette - winningItemIndexOffset) * uiItemWidth) + foolproofCenterOffset;
        
        float elapsedTime = 0f;
        Vector2 initialContainerPosition = rouletteItemsContainer.anchoredPosition;
        Vector2 targetContainerPosition = new Vector2(targetHorizontalPosition, initialContainerPosition.y);

        int infiniteLoopGuard = 0;
        float safeSpinDuration = Mathf.Max(0.1f, spinDurationInSeconds);

        while (elapsedTime < safeSpinDuration)
        {
            infiniteLoopGuard++;
            if (infiniteLoopGuard > 10000)
            {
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

        // Aseguramos que termine en la posición exacta
        rouletteItemsContainer.anchoredPosition = targetContainerPosition;
        PresentPlayerDecision();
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
            if (lootEntry.weaponData != null && lootEntry.weaponData.weaponIcon != null)
            {
                itemIconImage.sprite = lootEntry.weaponData.weaponIcon;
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

    private void PresentPlayerDecision()
    {
        UpdateWinningItemDisplay();
        decisionUiContainer.SetActive(true);
        keepWeaponButton.onClick.AddListener(AcceptWinningItem);
        discardWeaponButton.onClick.AddListener(DiscardWinningItem);
    }

    private void UpdateWinningItemDisplay()
    {
        if (generatedWinningLoot == null) return;

        if (winningWeaponIconDisplay != null)
        {
            if (generatedWinningLoot.weaponData != null && generatedWinningLoot.weaponData.weaponIcon != null)
            {
                winningWeaponIconDisplay.sprite = generatedWinningLoot.weaponData.weaponIcon;
            }
            else if (generatedWinningLoot.gameObjectPrefab != null)
            {
                SpriteRenderer prefabSpriteRenderer = generatedWinningLoot.gameObjectPrefab.GetComponent<SpriteRenderer>();
                if (prefabSpriteRenderer != null)
                {
                    winningWeaponIconDisplay.sprite = prefabSpriteRenderer.sprite;
                }
            }
        }

        if (winningWeaponNameText != null)
        {
            if (generatedWinningLoot.weaponData != null && !string.IsNullOrEmpty(generatedWinningLoot.weaponData.weaponName))
            {
                winningWeaponNameText.text = generatedWinningLoot.weaponData.weaponName;
            }
            else if (generatedWinningLoot.gameObjectPrefab != null)
            {
                winningWeaponNameText.text = generatedWinningLoot.gameObjectPrefab.name;
            }
        }
    }

    private void AcceptWinningItem()
    {
        SpawnWinningItem(generatedWinningLoot);
        FinalizeChestInteraction();
    }

    private void DiscardWinningItem()
    {
        FinalizeChestInteraction();
    }

    private void FinalizeChestInteraction()
    {
        rouletteUiWindow.SetActive(false);
        decisionUiContainer.SetActive(false);
        
        keepWeaponButton.onClick.RemoveAllListeners();
        discardWeaponButton.onClick.RemoveAllListeners();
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