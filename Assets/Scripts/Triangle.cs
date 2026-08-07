using UnityEngine;

public class Triangle : Shape
{
    private bool active = false;
    void Update()
    {
        if (active)
        {
            rb.AddTorque(Time.deltaTime * -50);
        }
    }
    public override void ToggleActive()
    {
        active = !active;
    }
}
