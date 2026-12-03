using UnityEngine;
using UnityEngine.Events;

public class CollisionEvent : MonoBehaviour
{
    [Header("Trigger Events")]
    public UnityEvent onTriggerEnter;
    public UnityEvent onTriggerExit;

    [Header("Collision Events")]
    public UnityEvent onCollisionEnter;
    public UnityEvent onCollisionExit;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger Enter: " + other.name);
        onTriggerEnter.Invoke();
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("Trigger Exit: " + other.name);
        onTriggerExit.Invoke();
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Collision Enter: " + collision.gameObject.name);
        onCollisionEnter.Invoke();
    }

    private void OnCollisionExit(Collision collision)
    {
        Debug.Log("Collision Exit: " + collision.gameObject.name);
        onCollisionExit.Invoke();
    }
}