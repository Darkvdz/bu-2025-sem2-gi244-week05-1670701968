using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCon3 : MonoBehaviour
{
    public float speed;
    private float horizontalInput;

    private float xRange;
    
    InputAction moveAction;
    InputAction fireAction;

    public GameObject pizzaPrefabs;
    public float fireCooldown;
    public float fireNext;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        fireAction = InputSystem.actions.FindAction("Shoot");

        xRange = Camera.main.orthographicSize * Camera.main.aspect;
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = moveAction.ReadValue<Vector2>().x;
        transform.Translate(horizontalInput * speed * Time.deltaTime * Vector3.right);
        
        float xClamped = Mathf.Clamp(transform.position.x,-xRange,xRange);
        transform.position = new Vector3(xClamped, transform.position.y, transform.position.z);

        if (fireAction.IsPressed() && Time.time >= fireNext)
        {
            fireNext = Time.time + fireCooldown;
            Instantiate(pizzaPrefabs,transform.position,Quaternion.identity);
        }
    }
}
