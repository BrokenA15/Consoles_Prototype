using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class RouletteChest : MonoBehaviour
{
    public LootTable ChestLootTable;
    public SpriteRenderer ChestSpriteRenderer;
    public Sprite OpenChestSprite;

    public GameObject RouletteUiWindow;
    public RectTransform RouletteItemsContainer;
    public GameObject RouletteItemUiPrefab;
    public AnimationCurve SpinSpeedEasingCurve;

    public GameObject DecisionUiContainer;
    public Button KeepWeaponButton;
    public Button DiscardWeaponButton;
    public Image WinningWeaponIconDisplay;
    public TMP_Text WinningWeaponNameText;

    public float DelayBeforeSpinAnimation = 0.6f;
    public float SpinDurationInSeconds = 4f;
    public float UiItemWidth = 150f;
    public int TotalItemsToGenerateInRoulette = 20;
    public int WinningItemIndexOffset = 3;

    private bool hasBeenOpened;
    private LootEntry generatedWinningLoot;
    private GameObject currentPlayer;
    private PlayerShoot playerShootComponent;
    private MovimientoJugador playerMovementComponent;
    private HabilidadesJugador playerAbilitiesComponent;

    public enum TipoDeCofre { Arma, Habilidad, Otro }
    public TipoDeCofre tipoTutorial = TipoDeCofre.Arma;

    private void Start()
    {
        if (RouletteUiWindow != null) RouletteUiWindow.SetActive(false);
        if (DecisionUiContainer != null) DecisionUiContainer.SetActive(false);
    }

    private void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
    }

    private void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
    }

    private void OnLocaleChanged(Locale locale)
    {
        UpdateWinningWeaponName();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !hasBeenOpened)
        {
            currentPlayer = collision.gameObject;
            playerShootComponent = currentPlayer.GetComponent<PlayerShoot>();
            playerMovementComponent = currentPlayer.GetComponent<MovimientoJugador>();
            playerAbilitiesComponent = currentPlayer.GetComponent<HabilidadesJugador>();
            TryOpenChest();
        }
    }

    public void TryOpenChest()
    {
        hasBeenOpened = true;

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlayChestOpen();
        }

        if (OpenChestSprite != null && ChestSpriteRenderer != null)
        {
            ChestSpriteRenderer.sprite = OpenChestSprite;
        }

        TogglePlayerState(true);
        PrepareUiForSpinSequence();
        StartCoroutine(ExecuteRouletteSpinAnimation());
    }

    private void TogglePlayerState(bool freeze)
    {
        if (currentPlayer == null) return;

        Rigidbody2D playerRigidbody = currentPlayer.GetComponent<Rigidbody2D>();
        if (playerRigidbody != null)
        {
            playerRigidbody.linearVelocity = Vector2.zero;
            playerRigidbody.simulated = !freeze;
        }

        if (playerShootComponent != null)
        {
            playerShootComponent.enabled = !freeze;
        }

        if (playerMovementComponent != null)
        {
            playerMovementComponent.puedeMoverse = !freeze;
        }
    }

    private void PrepareUiForSpinSequence()
    {
        RouletteUiWindow.SetActive(true);
        DecisionUiContainer.SetActive(false);

        KeepWeaponButton.onClick.RemoveAllListeners();
        DiscardWeaponButton.onClick.RemoveAllListeners();

        foreach (Transform child in RouletteItemsContainer)
        {
            Destroy(child.gameObject);
        }

        RouletteItemsContainer.anchoredPosition = new Vector2(0f, RouletteItemsContainer.anchoredPosition.y);
    }

    private IEnumerator ExecuteRouletteSpinAnimation()
    {
        float delayTimer = 0f;
        while (delayTimer < DelayBeforeSpinAnimation)
        {
            if (CheckSkipInput()) break;
            delayTimer += Time.unscaledDeltaTime;
            yield return null;
        }

        if (ChestLootTable == null) yield break;

        if (AudioManager.instance != null)
        {
            AudioManager.instance.StartRouletteSpin();
        }

        generatedWinningLoot = ChestLootTable.GetRandomEntry();
        InitializeRouletteSequence(generatedWinningLoot);

        float foolproofCenterOffset = UiItemWidth * 2f;
        float targetHorizontalPosition = -((TotalItemsToGenerateInRoulette - WinningItemIndexOffset) * UiItemWidth) + foolproofCenterOffset;

        float elapsedTime = 0f;
        Vector2 initialContainerPosition = RouletteItemsContainer.anchoredPosition;
        Vector2 targetContainerPosition = new Vector2(targetHorizontalPosition, initialContainerPosition.y);

        float safeSpinDuration = Mathf.Max(0.1f, SpinDurationInSeconds);

        while (elapsedTime < safeSpinDuration)
        {
            while (PauseManager.Instance != null && PauseManager.Instance.IsPaused)
            {
                yield return null;
            }

            if (CheckSkipInput())
            {
                break;
            }

            elapsedTime += Time.unscaledDeltaTime;
            float animationProgress = elapsedTime / safeSpinDuration;

            float easedProgress = animationProgress;
            if (SpinSpeedEasingCurve != null && SpinSpeedEasingCurve.length > 0)
            {
                easedProgress = SpinSpeedEasingCurve.Evaluate(animationProgress);
            }

            RouletteItemsContainer.anchoredPosition = Vector2.Lerp(initialContainerPosition, targetContainerPosition, easedProgress);
            yield return null;
        }

        if (AudioManager.instance != null)
        {
            AudioManager.instance.StopRouletteSpin();
        }

        RouletteItemsContainer.anchoredPosition = targetContainerPosition;
        PresentPlayerDecision();
    }

    private bool CheckSkipInput()
    {
        if (Keyboard.current != null && (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame)) return true;
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) return true;
        if (Gamepad.current != null && (Gamepad.current.buttonSouth.wasPressedThisFrame || Gamepad.current.buttonEast.wasPressedThisFrame)) return true;
        return false;
    }

    private void InitializeRouletteSequence(LootEntry winningLoot)
    {
        for (int i = 0; i < TotalItemsToGenerateInRoulette; i++)
        {
            LootEntry randomEntry = ChestLootTable.GetRandomEntry();

            if (i == TotalItemsToGenerateInRoulette - WinningItemIndexOffset)
            {
                randomEntry = winningLoot;
            }

            CreateRouletteUiItem(randomEntry, i);
        }
    }

    private void CreateRouletteUiItem(LootEntry lootEntry, int itemIndex)
    {
        if (RouletteItemUiPrefab == null) return;

        GameObject instantiatedUiItem = Instantiate(RouletteItemUiPrefab, RouletteItemsContainer);
        RectTransform itemRectTransform = instantiatedUiItem.GetComponent<RectTransform>();

        if (itemRectTransform != null)
        {
            itemRectTransform.anchoredPosition = new Vector2(itemIndex * UiItemWidth, 0f);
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
            else if (lootEntry.habilidadData != null && lootEntry.habilidadData.abilityIcon != null)
            {
                itemIconImage.sprite = lootEntry.habilidadData.abilityIcon;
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
        DecisionUiContainer.SetActive(true);
        KeepWeaponButton.onClick.AddListener(AcceptWinningItem);
        DiscardWeaponButton.onClick.AddListener(DiscardWinningItem);

        if (KeepWeaponButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(KeepWeaponButton.gameObject);
        }
    }

    private void UpdateWinningItemDisplay()
    {
        if (generatedWinningLoot == null) return;

        if (WinningWeaponIconDisplay != null)
        {
            if (generatedWinningLoot.weaponData != null
                && generatedWinningLoot.weaponData.weaponIcon != null)
            {
                WinningWeaponIconDisplay.sprite = generatedWinningLoot.weaponData.weaponIcon;
            }
            else if (generatedWinningLoot.habilidadData != null
                     && generatedWinningLoot.habilidadData.abilityIcon != null)
            {
                WinningWeaponIconDisplay.sprite = generatedWinningLoot.habilidadData.abilityIcon;
            }
        }

        if (WinningWeaponNameText != null)
        {
            UpdateWinningWeaponName();
        }
    }

    private void UpdateWinningWeaponName()
    {
        if (WinningWeaponNameText == null || generatedWinningLoot == null)
            return;

        if (generatedWinningLoot.weaponData != null && !string.IsNullOrEmpty(
                generatedWinningLoot.weaponData.localizationKey))
        {
            WinningWeaponNameText.text = LocalizationSettings.StringDatabase.GetLocalizedString(
                    "Languages", generatedWinningLoot.weaponData.localizationKey);
        }
        else if (generatedWinningLoot.habilidadData != null && !string.IsNullOrEmpty(
                     generatedWinningLoot.habilidadData.LocalizationAbilityKey))
        {
            WinningWeaponNameText.text = LocalizationSettings.StringDatabase.GetLocalizedString(
                    "Languages", generatedWinningLoot.habilidadData.LocalizationAbilityKey);
        }
    }

    private void AcceptWinningItem()
    {
        AssignItemDirectlyToPlayer(generatedWinningLoot);
        FinalizeChestInteraction();

        if (NPC.InstanciaActual != null && currentPlayer != null)
        {
            MovimientoJugador mov = currentPlayer.GetComponent<MovimientoJugador>();

            if (tipoTutorial == TipoDeCofre.Arma)
            {
                NPC.InstanciaActual.ExplicarArma(mov);
            }
            else if (tipoTutorial == TipoDeCofre.Habilidad)
            {
                NPC.InstanciaActual.ExplicarHabilidad(mov);
            }
        }
    }

    private void DiscardWinningItem()
    {
        FinalizeChestInteraction();
    }

    private void FinalizeChestInteraction()
    {
        RouletteUiWindow.SetActive(false);
        DecisionUiContainer.SetActive(false);

        KeepWeaponButton.onClick.RemoveAllListeners();
        DiscardWeaponButton.onClick.RemoveAllListeners();

        TogglePlayerState(false);
    }

    private void AssignItemDirectlyToPlayer(LootEntry winningLoot)
    {
        if (winningLoot == null || currentPlayer == null) return;

        if (winningLoot.weaponData != null && playerShootComponent != null)
        {
            playerShootComponent.SetWeapon(winningLoot.weaponData);
            
            if (BestiaryManager.Instance != null)
                BestiaryManager.Instance.DiscoverWeapon(winningLoot.weaponData);
        }
        else if (winningLoot.habilidadData != null && playerAbilitiesComponent != null)
        {
            playerAbilitiesComponent.EquiparHabilidad(winningLoot.habilidadData);
        }

        string nombreArma = "Ninguna";
        string nombreHabilidad = "Ninguna";

        if (playerShootComponent != null && playerShootComponent.CurrentWeapon != null)
        {
            nombreArma = playerShootComponent.CurrentWeapon.name;
        }

        if (playerAbilitiesComponent != null && playerAbilitiesComponent.habilidadEquipada != null)
        {
            nombreHabilidad = playerAbilitiesComponent.habilidadEquipada.name;
        }

        SaveManager.GuardarProgresoJugador(nombreArma, nombreHabilidad);
    }
}