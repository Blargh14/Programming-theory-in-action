using UnityEngine;
using UnityEngine.InputSystem;

public class Shape : MonoBehaviour
{
    private float pointToOrtho;
    private InputAction mouseClick;
    private InputAction mouseMove;
    public Rigidbody2D rb {get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        mouseClick = InputSystem.actions.FindAction("Click");
        mouseMove = InputSystem.actions.FindAction("Point");
        rb = GetComponent<Rigidbody2D>();
    }

    public virtual void ToggleActive()
    {
        
    }
}

// Every object has an Active() that the eye can use.

// Every object inherits from SHAPE

// Every Active() does something different

// Every shape has a RB component that the eye can GET (encapsulation)