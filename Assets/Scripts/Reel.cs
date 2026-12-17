using UnityEngine;

public class Reel : MonoBehaviour
{
    [SerializeField] private Transform reel;
    [SerializeField] private float moveSpeed = 25f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 position = reel.position;

        float deltaY = moveSpeed * Time.deltaTime;

        reel.position = new Vector3(position.x, position.y + deltaY, position.y);

        if (reel.position.y >= 5.97)
        {
            reel.position = new Vector3(position.x, 0f, position.y);
        }
    }
}
