using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class DeckManager : MonoBehaviour
{
    public static DeckManager Instance { get; private set; }

    [Header("Prefabs & References")]
    public Unit unitBasePrefab;

    [Header("Deck Setup")]
    public List<CardInfo> initialDeck = new List<CardInfo>();

    [Header("UI Slots")]
    public Button[] handButtons;
    public Text[] handNameTexts;
    public Text[] handCostTexts;
    public Image[] handBackgrounds;

    [Header("Selected Card Lift")]
    public float liftOffsetY = 24f;
    public float liftSpeed = 16f;

    [Header("Next Card UI")]
    public Text nextCardNameText;
    public Text nextCardCostText;
    public Image nextCardBackground;

    [Header("Placement Feedback")]
    public GameObject placementGhost;

    private readonly List<CardInfo> currentHand = new List<CardInfo>();
    private readonly Queue<CardInfo> cardQueue = new Queue<CardInfo>();
    private Vector2[] defaultSlotPositions;
    private int selectedSlot = -1;

    public CardInfo SelectedCard =>
        (selectedSlot >= 0 && selectedSlot < currentHand.Count) ? currentHand[selectedSlot] : null;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        BuildDeckInCode();
        InitializeDeck();
    }

    private void Start()
    {
        EnsureUIReferences();
        CacheDefaultSlotPositions();

        if (handButtons != null)
        {
            for (int i = 0; i < handButtons.Length; i++)
            {
                if (handButtons[i] == null) continue;
                int index = i;
                handButtons[i].onClick.AddListener(() => OnCardSlotClicked(index));
            }
        }

        UpdateUI();
    }

    public void EnsureUIReferences()
    {
        bool needsButtons = handButtons == null || handButtons.Length == 0 || handButtons[0] == null;
        if (!needsButtons) return;

        GameObject deckPanel = GameObject.Find("DeckPanel");
        if (deckPanel == null) return;

        handButtons = new Button[4];
        handBackgrounds = new Image[4];

        for (int i = 0; i < 4; i++)
        {
            Transform slot = deckPanel.transform.Find($"CardSlot_{i}");
            if (slot != null)
            {
                handButtons[i] = slot.GetComponent<Button>();
                handBackgrounds[i] = slot.GetComponent<Image>();
            }
        }

        if (nextCardBackground == null)
        {
            Transform nc = deckPanel.transform.Find("NextCardSlot");
            if (nc != null) nextCardBackground = nc.GetComponent<Image>();
        }
    }

    private void CacheDefaultSlotPositions()
    {
        if (handButtons == null) return;

        defaultSlotPositions = new Vector2[handButtons.Length];
        for (int i = 0; i < handButtons.Length; i++)
        {
            if (handButtons[i] != null)
            {
                RectTransform rt = handButtons[i].GetComponent<RectTransform>();
                if (rt != null)
                {
                    defaultSlotPositions[i] = rt.anchoredPosition;
                }
            }
        }
    }

    private void InitializeDeck()
    {
        currentHand.Clear();
        cardQueue.Clear();

        for (int i = 0; i < 4 && i < initialDeck.Count; i++)
        {
            currentHand.Add(initialDeck[i]);
        }

        for (int i = 4; i < initialDeck.Count; i++)
        {
            cardQueue.Enqueue(initialDeck[i]);
        }
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.MatchEnded)
        {
            selectedSlot = -1;
            AnimateCardLift();
            return;
        }

        UpdateEnergyButtonsState();
        HandlePlacementInput();
        AnimateCardLift();
    }

    private void OnCardSlotClicked(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= currentHand.Count) return;

        CardInfo card = currentHand[slotIndex];
        if (GameManager.Instance != null && GameManager.Instance.Energy < card.cost)
        {
            Audio.PlayNoEnergy();
            return;
        }

        Audio.PlayCardClick();
        selectedSlot = (selectedSlot == slotIndex) ? -1 : slotIndex;
    }

    private void HandlePlacementInput()
    {
        if (selectedSlot == -1) return;

        CardInfo card = SelectedCard;
        if (card == null)
        {
            selectedSlot = -1;
            return;
        }

        bool leftClick = false;
        bool rightClick = false;
        Vector3 pointerScreenPos = Vector3.zero;

#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null)
        {
            leftClick = Mouse.current.leftButton.wasPressedThisFrame;
            rightClick = Mouse.current.rightButton.wasPressedThisFrame;
            Vector2 mPos = Mouse.current.position.ReadValue();
            pointerScreenPos = new Vector3(mPos.x, mPos.y, 0f);
        }
#endif

#if ENABLE_LEGACY_INPUT_MANAGER
        if (!leftClick && Input.GetMouseButtonDown(0))
        {
            leftClick = true;
            pointerScreenPos = Input.mousePosition;
        }
        if (!rightClick && Input.GetMouseButtonDown(1))
        {
            rightClick = true;
        }
#endif

        if (rightClick)
        {
            selectedSlot = -1;
            return;
        }

        if (leftClick)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return;
            }

            Vector3 mouseWorld = Camera.main != null ? Camera.main.ScreenToWorldPoint(pointerScreenPos) : Vector3.zero;
            mouseWorld.z = 0f;

            TryPlayCard(selectedSlot, mouseWorld);
        }
    }

    public bool TryPlayCard(int slotIndex, Vector3 worldPosition)
    {
        if (slotIndex < 0 || slotIndex >= currentHand.Count) return false;
        CardInfo card = currentHand[slotIndex];

        if (GameManager.Instance.Energy < card.cost)
            return false;

        if (card.cardType == CardType.Troop)
        {
            if (worldPosition.y > 0.2f || Mathf.Abs(worldPosition.x) > 5.4f || worldPosition.y < -7.8f)
            {
                return false;
            }

            SpawnTroop(card, worldPosition, true);
        }
        else if (card.cardType == CardType.Spell)
        {
            CastSpell(card, worldPosition, true);
        }

        GameManager.Instance.SpendEnergy(card.cost);

        CardInfo played = currentHand[slotIndex];
        if (cardQueue.Count > 0)
        {
            CardInfo next = cardQueue.Dequeue();
            currentHand[slotIndex] = next;
            cardQueue.Enqueue(played);
        }

        selectedSlot = -1;
        UpdateUI();
        return true;
    }

    public Unit SpawnTroop(CardInfo card, Vector3 position, bool isPlayer)
    {
        Unit unit = Instantiate(unitBasePrefab, position, Quaternion.identity);
        unit.gameObject.SetActive(true);

        unit.isPlayer = isPlayer;
        unit.unitId = card.id;
        unit.unitName = card.cardName;
        unit.maxHp = card.maxHp;
        unit.hp = card.maxHp;
        unit.damage = card.damage;
        unit.moveSpeed = card.moveSpeed;
        unit.attackRange = card.attackRange;
        unit.attackInterval = card.attackInterval;
        unit.category = card.unitCategory;
        unit.attackableTargets = card.targetCategories;
        unit.isRanged = card.isRanged;
        unit.projectileSpeed = card.projectileSpeed;
        unit.barOffsetY = card.healthBarOffsetY > 0f ? card.healthBarOffsetY : 0.70f;
        unit.barWidth = card.healthBarWidth > 0f ? card.healthBarWidth : 0.44f;
        unit.projectileSprite = card.projectileSprite;
        unit.projectileScale = card.projectileScale > 0f ? card.projectileScale : 0.5f;
        unit.projectileRotationOffset = card.projectileRotationOffset;
        float s = card.modelScale > 0f ? card.modelScale : 1f;
        unit.transform.localScale = new Vector3(s, s, 1f);

        Visuals.ApplyUnitVisuals(unit, card.id, isPlayer);
        Audio.PlaySpawn(card.id);

        return unit;
    }

    public void CastSpell(CardInfo card, Vector3 position, bool isPlayer)
    {
        if (card.spellType == SpellType.Damage)
        {
            Spell.CastFireball(position, card.spellRadius, card.spellPower, isPlayer);
        }
        else if (card.spellType == SpellType.Heal)
        {
            Spell.CastHeal(position, card.spellRadius, card.spellPower, isPlayer);
        }
    }

    private void AnimateCardLift()
    {
        if (handButtons == null || defaultSlotPositions == null) return;

        float t = 1f - Mathf.Exp(-liftSpeed * Time.unscaledDeltaTime);

        for (int i = 0; i < handButtons.Length && i < defaultSlotPositions.Length; i++)
        {
            if (handButtons[i] == null) continue;
            RectTransform rt = handButtons[i].GetComponent<RectTransform>();
            if (rt == null) continue;

            Vector2 targetPos = defaultSlotPositions[i];
            if (i == selectedSlot)
            {
                targetPos.y += liftOffsetY;
            }

            rt.anchoredPosition = Vector2.Lerp(rt.anchoredPosition, targetPos, t);
        }
    }

    private void UpdateUI()
    {
        if (handButtons == null) return;

        for (int i = 0; i < handButtons.Length; i++)
        {
            if (handButtons[i] == null) continue;

            if (i < currentHand.Count)
            {
                CardInfo card = currentHand[i];
                handButtons[i].gameObject.SetActive(true);

                if (handNameTexts != null && i < handNameTexts.Length && handNameTexts[i] != null)
                {
                    handNameTexts[i].text = card.cardName;
                    handNameTexts[i].gameObject.SetActive(card.cardSprite == null);
                }

                if (handCostTexts != null && i < handCostTexts.Length && handCostTexts[i] != null)
                {
                    handCostTexts[i].text = card.cost.ToString();
                }

                if (handBackgrounds != null && i < handBackgrounds.Length && handBackgrounds[i] != null)
                {
                    if (card.cardSprite != null)
                    {
                        handBackgrounds[i].sprite = card.cardSprite;
                    }
                    else
                    {
                        handBackgrounds[i].sprite = null;
                    }
                }
            }
            else
            {
                handButtons[i].gameObject.SetActive(false);
            }
        }

        if (cardQueue.Count > 0)
        {
            CardInfo next = cardQueue.Peek();
            if (nextCardNameText != null)
            {
                nextCardNameText.text = next.cardName;
                nextCardNameText.gameObject.SetActive(next.cardSprite == null);
            }
            if (nextCardCostText != null)
            {
                nextCardCostText.text = next.cost.ToString();
            }
            if (nextCardBackground != null)
            {
                if (next.cardSprite != null)
                {
                    nextCardBackground.sprite = next.cardSprite;
                    nextCardBackground.color = Color.white;
                }
                else
                {
                    nextCardBackground.sprite = null;
                    nextCardBackground.color = next.cardColor * 0.7f;
                }
            }
        }
    }

    private void UpdateEnergyButtonsState()
    {
        if (handButtons == null) return;
        float currentEnergy = GameManager.Instance != null ? GameManager.Instance.Energy : 0f;

        for (int i = 0; i < handButtons.Length; i++)
        {
            if (handButtons[i] == null) continue;

            if (i < currentHand.Count)
            {
                bool canAfford = currentEnergy >= currentHand[i].cost;
                handButtons[i].interactable = canAfford;

                if (handBackgrounds != null && i < handBackgrounds.Length && handBackgrounds[i] != null)
                {
                    Color baseColor = currentHand[i].cardSprite != null
                        ? Color.white
                        : currentHand[i].cardColor * 0.9f;

                    handBackgrounds[i].color = new Color(baseColor.r, baseColor.g, baseColor.b, canAfford ? 1f : 0.78f);
                }
            }
        }
    }

    private void BuildDeckInCode()
    {
        initialDeck = new List<CardInfo>
    {
        new CardInfo
        {
            id = "warrior", cardName = "Warrior", cost = 3, cardType = CardType.Troop,
            cardColor = new Color(0.35f, 0.7f, 1f),
            cardSprite = Resources.Load<Sprite>("Sprites/cards/card_warrior"),
            maxHp = 1766f, damage = 202f, moveSpeed = 0.85f, attackRange = 0.85f, attackInterval = 1.2f,
            unitCategory = TargetCategory.Ground,
            targetCategories = TargetCategory.Ground | TargetCategory.Building,
            isRanged = false, modelScale = 0.575f, healthBarOffsetY = 0.50f, healthBarWidth = 0.30f
        },
        new CardInfo
        {
            id = "archer", cardName = "Archer", cost = 3, cardType = CardType.Troop,
            cardColor = new Color(0.45f, 1f, 0.55f),
            cardSprite = Resources.Load<Sprite>("Sprites/cards/card_archer"),
            maxHp = 600f, damage = 220f, moveSpeed = 0.75f, attackRange = 1.5f, attackInterval = 0.9f,
            unitCategory = TargetCategory.Ground,
            targetCategories = TargetCategory.Ground | TargetCategory.Air | TargetCategory.Building,
            isRanged = true, projectileSpeed = 7.5f,
            projectileSprite = Resources.Load<Sprite>("Sprites/projectiles/arrow"),
            projectileScale = 0.4f,
            modelScale = 0.475f, healthBarOffsetY = 0.50f, healthBarWidth = 0.30f
        },
        new CardInfo
        {
            id = "golem", cardName = "Golem", cost = 5, cardType = CardType.Troop,
            cardColor = new Color(0.75f, 0.5f, 0.95f),
            cardSprite = Resources.Load<Sprite>("Sprites/cards/card_golem"),
            maxHp = 4000f, damage = 250f, moveSpeed = 0.45f, attackRange = 0.9f, attackInterval = 1.5f,
            unitCategory = TargetCategory.Ground,
            targetCategories = TargetCategory.Building,
            isRanged = false, modelScale = 1.15f, healthBarOffsetY = 1.05f, healthBarWidth = 0.60f
        },
        new CardInfo
        {
            id = "drone", cardName = "Drone", cost = 4, cardType = CardType.Troop,
            cardColor = new Color(0.2f, 0.95f, 0.9f),
            cardSprite = Resources.Load<Sprite>("Sprites/cards/card_drone"),
            maxHp = 850f, damage = 300f, moveSpeed = 0.95f, attackRange = 1.2f, attackInterval = 1.5f,
            unitCategory = TargetCategory.Air,
            targetCategories = TargetCategory.Ground | TargetCategory.Building,
            isRanged = true, projectileSpeed = 8f,
            projectileSprite = Resources.Load<Sprite>("Sprites/projectiles/bullet"),
            projectileScale = 0.3f,
            modelScale = 1.1f, healthBarOffsetY = 0.82f, healthBarWidth = 0.44f
        },
        new CardInfo
        {
            id = "fireball", cardName = "Fireball", cost = 4, cardType = CardType.Spell,
            cardColor = new Color(1f, 0.45f, 0.15f),
            cardSprite = Resources.Load<Sprite>("Sprites/cards/card_fireball"),
            spellType = SpellType.Damage, spellRadius = 2.2f, spellPower = 700f
        },
        new CardInfo
        {
            id = "heal", cardName = "Heal", cost = 3, cardType = CardType.Spell,
            cardColor = new Color(0.3f, 1f, 0.45f),
            cardSprite = Resources.Load<Sprite>("Sprites/cards/card_heal"),
            spellType = SpellType.Heal, spellRadius = 2.5f, spellPower = 500f
        }
    };
    }
}