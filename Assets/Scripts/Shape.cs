using UnityEngine;
using UnityEngine.InputSystem;

public class Shape : MonoBehaviour
{
    private float pointToOrtho;
    private InputAction mouseClick;
    private InputAction mouseMove;
    private Rigidbody2D rb;
    private int beamStrength = 1000;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mouseClick = InputSystem.actions.FindAction("Click");
        mouseMove = InputSystem.actions.FindAction("Point");
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (mouseClick.IsPressed())
        {   
            Ray ray = Camera.main.ScreenPointToRay(mouseMove.ReadValue<Vector2>());
            var v3 = ray.GetPoint(9.7f);
            var direction = new Vector2(v3.x, v3.y) - rb.position;
            rb.AddForce(direction * beamStrength * Time.deltaTime, ForceMode2D.Force);
        }

        if (mouseClick.WasPressedThisFrame())
        {
            rb.linearDamping = 1;
        }

        if (mouseClick.WasReleasedThisFrame())
        {
            rb.linearDamping = 0;
        }
    }

    public virtual void Active()
    {
        
    }
}

// Every object has an Active() that the eye can use.

// Every object inherits from SHAPE

// Every Active() does something different

// Every shape has a RB component that the eye can GET (encapsulation)