using UnityEngine;
using UnityEngine.Events;

public class Entity : MonoBehaviour
{
    public bool active = false; // If entity is active
    public UnityEvent onActivate = new UnityEvent(); // Event triggered when entity is activated
    public UnityEvent onDeactivate = new UnityEvent(); // Event triggered when entity is deactivated

    public void ToggleActive()
    {
        if (active) Deactivate();
        else Activate();
    }

    public void Active()
    {
        active = true;
        onActive.Invoke();
    }

    public void Deactivate()
    {
        active = false;
        onDeactivate.Invoke();
    }
}
