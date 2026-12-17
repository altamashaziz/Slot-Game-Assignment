using System.Collections;
using UnityEngine;

public class SlotHandle : MonoBehaviour
{
    [SerializeField] private ReelMiddle[] reels;
    [SerializeField] private ReelSides[] sideReels;

    [Header("Handle Visuals")]
    [SerializeField] private SpriteRenderer handleRenderer;
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite bentSprite;
    [SerializeField] private float bentZAngle = -35f; // Adjust sign (+ or -) for your handle's direction
    [SerializeField] private float pullDuration = 0.15f;
    [SerializeField] private float returnDuration = 0.25f;

    private int remainingReels;
    private bool canPull = true;
    private Quaternion restRotation;
    private Coroutine handleAnimRoutine;

    private void Awake()
    {
        if (handleRenderer == null)
            handleRenderer = GetComponent<SpriteRenderer>();

        if (normalSprite == null && handleRenderer != null)
            normalSprite = handleRenderer.sprite;

        restRotation = transform.localRotation;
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

        canPull = false;
        remainingReels = totalReels;

        if (handleAnimRoutine != null)
            StopCoroutine(handleAnimRoutine);

        handleAnimRoutine = StartCoroutine(AnimateHandlePull());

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

    private IEnumerator AnimateHandlePull()
    {
        Quaternion targetRotation = restRotation * Quaternion.Euler(0f, 0f, bentZAngle);

        // 1. Swap to bent sprite and rotate down
        if (handleRenderer != null && bentSprite != null)
            handleRenderer.sprite = bentSprite;

        float elapsed = 0f;
        Quaternion startRot = transform.localRotation;

        while (elapsed < pullDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / pullDuration);
            transform.localRotation = Quaternion.Lerp(startRot, targetRotation, t);
            yield return null;
        }
        transform.localRotation = targetRotation;

        // Brief hold at bottom so the bent pose reads clearly
        yield return new WaitForSeconds(0.08f);

        // 2. Rotate back to resting position and restore normal sprite
        elapsed = 0f;
        startRot = transform.localRotation;

        while (elapsed < returnDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / returnDuration);
            // Ease-out curve feels more natural than linear
            float smoothT = 1f - Mathf.Pow(1f - t, 2f);
            transform.localRotation = Quaternion.Lerp(startRot, restRotation, smoothT);
            yield return null;
        }

        transform.localRotation = restRotation;

        if (handleRenderer != null && normalSprite != null)
            handleRenderer.sprite = normalSprite;
    }

    private void HandleReelFinished()
    {
        remainingReels--;

        if (remainingReels <= 0)
        {
            remainingReels = 0;
            canPull = true;
        }
    }
}
