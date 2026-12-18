using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class SlotHandle : MonoBehaviour
{
    [SerializeField] private ReelMiddle[] reels;
    [SerializeField] private ReelSides[] sideReels;

    [Header("Currency")]
    [SerializeField] private CurrencyWallet wallet;
    [SerializeField] private int spinCost = 10;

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
    }

    private void OnMouseDown()
    {
        PullHandle();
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
            int payout = (SlotSymbol)left switch
            {
                SlotSymbol.Seven => 100,
                SlotSymbol.TripleBar => 50,
                SlotSymbol.Bell => 25,
                SlotSymbol.Cherry => 10,
                _ => 0
            };

            if (payout > 0)
                wallet?.AddCoins(payout);
        }
    }

    public enum SlotSymbol
    {
        Seven = 0,
        Cherry = 1,
        Bell = 2,
        TripleBar = 3
    }

}
