using UnityEngine;

public class FloatObject : MonoBehaviour
{
    public float height = 0.5f;
    public float speed = 2f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float yOffset = Mathf.Sin(Time.time * speed) * height;

        transform.position =
            startPosition + Vector3.up * yOffset;
    }
}