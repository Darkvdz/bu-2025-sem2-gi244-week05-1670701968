
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed;

    private float xRange;

    public GameObject projectilePrefab;
    public float fireCooldown;
    public float fireNext;
        
    private float horizontalInput;

    private InputAction moveAction;
    private InputAction shootAction;

    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        shootAction = InputSystem.actions.FindAction("Shoot");
     
        xRange = Camera.main.orthographicSize * Camera.main.aspect;
    }

    // Update is called once per frame
    void Update()
    {
        var t =  Time.time;
        
        horizontalInput = moveAction.ReadValue<Vector2>().x;
        transform.Translate(horizontalInput * speed * Time.deltaTime * Vector3.right);
        
        float xClamped = Mathf.Clamp(transform.position.x,-xRange,xRange);
        
        transform.position = new Vector3(xClamped,transform.position.y, transform.position.z);
        
        if (shootAction.IsPressed() && t >= fireNext)
        {
            fireNext = t + fireCooldown;
            Instantiate(projectilePrefab, transform.position, Quaternion.identity);
        }
        
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(new Vector3(-xRange, transform.position.y, transform.position.z), new Vector3(xRange, transform.position.y, transform.position.z));
    }
}

