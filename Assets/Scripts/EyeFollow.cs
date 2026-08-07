using UnityEngine;
using UnityEngine.InputSystem;

public class EyeFollow : MonoBehaviour
{
    private InputAction mouseClick;
    private InputAction mouseMove;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mouseClick = InputSystem.actions.FindAction("Click");
        mouseMove = InputSystem.actions.FindAction("Point");
    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(mouseMove.ReadValue<Vector2>());
        var v3 = ray.GetPoint(9.7f);
        var direction = new Vector2(v3.x, v3.y) - new Vector2(transform.position.x, transform.position.y);
        transform.eulerAngles = new Vector3(0,0,Vector3.Angle(direction, Vector3.left) - 90);
    }
}
