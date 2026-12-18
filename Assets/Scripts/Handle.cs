using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SlotHandle : MonoBehaviour
{
    [SerializeField] private ReelMiddle[] reels;
    [SerializeField] private ReelSides[] sideReels;

    [Header("Currency")]
    [SerializeField] private CurrencyWallet wallet;
    [SerializeField] private int spinCost = 10;

    [Header("Bet UI")]
    [SerializeField] private Button bet10Button;
    [SerializeField] private Button bet50Button;
    [SerializeField] private Button bet100Button;

    [Header("Handle Visuals")]
    [SerializeField] private SpriteRenderer handleRenderer;
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite bentSprite;
    [SerializeField] private float flickHoldDuration = 0.2f;

    private int remainingReels;
    private bool canPull = true;
    private Coroutine handleAnimRoutine;

    private void Awake()
    {
        if (handleRenderer == null)
            handleRenderer = GetComponent<SpriteRenderer>();

        if (normalSprite == null && handleRenderer != null)
            normalSprite = handleRenderer.sprite;

        if (wallet == null)
            wallet = FindAnyObjectByType<CurrencyWallet>();

        if (bet10Button != null) bet10Button.onClick.AddListener(() => SetBet(10));
        if (bet50Button != null) bet50Button.onClick.AddListener(() => SetBet(50));
        if (bet100Button != null) bet100Button.onClick.AddListener(() => SetBet(100));

        SetBet(10);
    }

    private void OnMouseDown()
    {
        PullHandle();
    }

    public void SetBet(int amount)
    {
        if (!canPull) return;
        if (amount != 10 && amount != 50 && amount != 100) return;

        spinCost = amount;
        RefreshBetButtons();
    }

    public void PullHandle()
    {
        if (!canPull) return;

        int middleCount = reels != null ? reels.Length : 0;
        int sideCount = sideReels != null ? sideReels.Length : 0;
        int totalReels = middleCount + sideCount;

        if (totalReels == 0) return;

        if (wallet == null || !wallet.TrySpend(spinCost))
            return;

        canPull = false;
        remainingReels = totalReels;
        RefreshBetButtons();

        if (handleAnimRoutine != null)
            StopCoroutine(handleAnimRoutine);

        handleAnimRoutine = StartCoroutine(FlickHandle());

        if (reels != null)
        {
            foreach (ReelMiddle reel in reels)
            {
                if (reel != null)
                    reel.StartSpin(HandleReelFinished);
            }
        }

        if (sideReels != null)
        {
            foreach (ReelSides sideReel in sideReels)
            {
                if (sideReel != null)
                    sideReel.StartSpin(HandleReelFinished);
            }
        }
    }

    private IEnumerator FlickHandle()
    {
        if (handleRenderer != null && bentSprite != null)
            handleRenderer.sprite = bentSprite;

        yield return new WaitForSeconds(flickHoldDuration);

        if (handleRenderer != null && normalSprite != null)
            handleRenderer.sprite = normalSprite;

        handleAnimRoutine = null;
    }

    private void HandleReelFinished()
    {
        remainingReels--;

        if (remainingReels <= 0)
        {
            remainingReels = 0;
            CheckWin();
            canPull = true;
            RefreshBetButtons();
        }
    }

    private void CheckWin()
    {
        if (reels == null || sideReels == null) return;
        if (reels.Length < 1 || sideReels.Length < 2) return;
        if (sideReels[0] == null || reels[0] == null || sideReels[1] == null) return;

        int left = sideReels[0].ResultSymbolIndex;
        int middle = reels[0].ResultSymbolIndex;
        int right = sideReels[1].ResultSymbolIndex;

        if (left == middle && middle == right)
        {
            int basePayout = (SlotSymbol)left switch
            {
                SlotSymbol.Seven => 100,
                SlotSymbol.TripleBar => 50,
                SlotSymbol.Bell => 25,
                SlotSymbol.Cherry => 10,
                _ => 0
            };

            float multiplier = spinCost / 10f;
            int payout = Mathf.RoundToInt(basePayout * multiplier);

            if (payout > 0)
                wallet?.AddCoins(payout);
        }
    }

    private void RefreshBetButtons()
    {
        UpdateBetButton(bet10Button, 10);
        UpdateBetButton(bet50Button, 50);
        UpdateBetButton(bet100Button, 100);

        if (EventSystem.current != null)
        {
            Button selectedButton = GetSelectedBetButton();
            if (selectedButton != null && selectedButton.interactable)
                EventSystem.current.SetSelectedGameObject(selectedButton.gameObject);
        }
    }


    private void UpdateBetButton(Button button, int amount)
    {
        if (button == null) return;

        bool canAfford = wallet != null && wallet.Coins >= amount;
        button.interactable = canPull && canAfford;
    }

    private IEnumerator Start()
    {
        RefreshBetButtons();

        yield return null;

        RefreshBetButtons();
    }

    public enum SlotSymbol
    {
        Seven = 0,
        Cherry = 1,
        Bell = 2,
        TripleBar = 3
    }

    private Button GetSelectedBetButton()
    {
        return spinCost switch
        {
            100 => bet100Button,
            50 => bet50Button,
            _ => bet10Button
        };
    }

    private void Update()
    {
        if (!canPull || EventSystem.current == null) return;

        if (EventSystem.current.currentSelectedGameObject == null)
        {
            Button selectedButton = GetSelectedBetButton();
            if (selectedButton != null && selectedButton.interactable)
                EventSystem.current.SetSelectedGameObject(selectedButton.gameObject);
        }
    }

}
