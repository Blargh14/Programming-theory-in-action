using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class EyeFollow : MonoBehaviour
{
    private InputAction mouseClick;
    private InputAction mouseMove;
    private int beamStrength = 1000;
    private GameObject grabbedObject;
    private Rigidbody2D grabbedObjectRB;
    private bool hasObject = false;
    private GameObject pupil;
    private LineRenderer beam;
    private bool hasBeam;
    private FrankensteinsCurve beamSmoother;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mouseClick = InputSystem.actions.FindAction("Click");
        mouseMove = InputSystem.actions.FindAction("Point");
        pupil = GameObject.Find("Pupil");
        hasBeam = false;
    }

    // Update is called once per frame
    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(mouseMove.ReadValue<Vector2>());
        var v3 = ray.GetPoint(9.7f);
        var eyeDirection = new Vector2(v3.x, v3.y) - new Vector2(transform.position.x, transform.position.y);
        transform.eulerAngles = new Vector3(0,0,Vector3.Angle(eyeDirection, Vector3.left) - 90);


        if (mouseClick.WasPressedThisFrame())
        {
            grabbedObject = GrabObject(new Vector2(v3.x, v3.y));
            if (hasObject)
            {
                grabbedObjectRB = grabbedObject.GetComponent<Shape>().rb;
                grabbedObject.GetComponent<Shape>().ToggleActive();
                grabbedObjectRB.linearDamping = 1;

                hasBeam = true;
                beam = gameObject.AddComponent<LineRenderer>();
                beam.positionCount = 3;
                beam.sortingOrder = 5;
                beam.material = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Line.mat");

                beam.startColor = new Color(0f, 0f, 0f, .7f);
                beam.endColor = new Color(0f, 0f, 0f, .7f);;

                beam.startWidth = 0.1f;
                beam.endWidth = 0.1f;
                beamSmoother = gameObject.AddComponent<FrankensteinsCurve>();
            }
        }

        if (hasBeam)
        {
            beam.positionCount = 3;
            beam.SetPosition(0, pupil.transform.position);
            beam.SetPosition(1, v3);
            beam.SetPosition(2, grabbedObjectRB.position);
            beamSmoother.SmoothPath();
        }

        if (mouseClick.IsPressed())
        {
            if (pupil.transform.localScale.x < 1.4)
            {
                pupil.transform.localScale *= 1 + Time.deltaTime;
            }
        } else
        {
            if (pupil.transform.localScale.x > .83)
            {
                pupil.transform.localScale /= 1 + Time.deltaTime;
            }
        }

        if (mouseClick.IsPressed() && hasObject)
        {
            var beamDirection = new Vector2(v3.x, v3.y) - new Vector2(grabbedObjectRB.position.x, grabbedObjectRB.position.y);
            grabbedObjectRB.AddForce(beamDirection * beamStrength * Time.deltaTime, ForceMode2D.Force);
            if (pupil.transform.localScale.x < 1.4)
            {
                pupil.transform.localScale *= 1 + Time.deltaTime;
            }
        }

        if (mouseClick.WasReleasedThisFrame() && hasObject)
        {
            grabbedObjectRB.linearDamping = 0;
            hasObject = false;
            grabbedObject.GetComponent<Shape>().ToggleActive();
            
            hasBeam = false;
            Destroy(beamSmoother);
            Destroy(beam);
        }
    }

    GameObject GrabObject(Vector2 v2)
    {
        RaycastHit2D hit = Physics2D.Raycast(v2, Vector2.right, 0);
        if (hit.rigidbody)
        {
            hasObject = true;
            return hit.rigidbody.gameObject;
        }
        return null;
    }
}
