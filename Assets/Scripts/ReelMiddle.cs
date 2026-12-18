using System;
using UnityEngine;

public class ReelMiddle : MonoBehaviour
{
    [SerializeField] private Transform reel;
    [SerializeField] private float startSpeed = 25f;
    [SerializeField] private int targetLoops = 30;
    [SerializeField] private int slowLoops = 26;

    [SerializeField] private int resultSymbolIndex;
    public int ResultSymbolIndex => resultSymbolIndex;
    private float moveSpeed;
    private int elapsedLoops;
    private float resultIndex;
    private bool isSpinning;
    private Action onSpinComplete;

    void Start()
    {
        if (reel == null) reel = transform;
    }

    public void StartSpin(Action onComplete)
    {
        onSpinComplete = onComplete;
        elapsedLoops = 0;
        moveSpeed = startSpeed;
        resultSymbolIndex = UnityEngine.Random.Range(0, 4);
        resultIndex = ResultSymbolIndex * 1.5f;
        isSpinning = true;
    }

    void Update()
    {
        if (!isSpinning) return;

        if (elapsedLoops <= 4) moveSpeed = 5f;
        else if (elapsedLoops >= slowLoops) moveSpeed = 4f;
        else moveSpeed = startSpeed;

        Vector3 position = reel.position;

        if (elapsedLoops >= targetLoops && Mathf.Abs(reel.position.y - resultIndex) < 0.2f)
        {
            reel.position = new Vector3(position.x, resultIndex + 0.5f, position.z);
            reel.position = new Vector3(position.x, resultIndex, position.z);
            moveSpeed = 0f;
            isSpinning = false;

            Action callback = onSpinComplete;
            onSpinComplete = null;
            callback?.Invoke();
            return;
        }

        float deltaY = moveSpeed * Time.deltaTime;
        reel.position = new Vector3(position.x, position.y + deltaY, position.z);

        if (reel.position.y >= 5.97f)
        {
            reel.position = new Vector3(position.x, 0f, position.z);
            elapsedLoops += 1;
        }
    }
}
