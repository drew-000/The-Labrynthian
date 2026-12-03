using UnityEngine;
public class Elevator : MonoBehaviour
{
    public float speed = 1f;
    public bool elevateOn = false;
    public Transform xrOrigin;

    void Update()
    {
        if (elevateOn)
        {
            transform.position += Vector3.up * speed * Time.deltaTime;
            xrOrigin.position = transform.position;
        }
    }

    public void StartElevator()
    {
        xrOrigin.SetParent(transform, true);
        elevateOn = true;
    }

    public void StopElevator()
    {
        elevateOn = false;
        xrOrigin.SetParent(null, true);
    }
}