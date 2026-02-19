using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCon2 : MonoBehaviour
{ 
    public float speed = 5.0f;
    private float horiInput;

    public float xRange;
    
    InputAction moveAction;
    InputAction shootAction;

    public GameObject Bullet;
    public float shootCooldown;
    private float shootNext;

    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        shootAction = InputSystem.actions.FindAction("Shoot");

        xRange = Camera.main.orthographicSize * Camera.main.aspect;
        
    }

    private void Update()
    {
        horiInput =  moveAction.ReadValue<Vector2>().x;
        transform.Translate(horiInput * speed * Time.deltaTime * Vector3.right);
        
        float xClamped = Mathf.Clamp(transform.position.x, -xRange, xRange);
        transform.position = new Vector3(xClamped, transform.position.y, transform.position.z);

        if (shootAction.IsPressed() && Time.time >= shootNext)
        {
            shootNext = Time.time + shootCooldown;
            Instantiate(Bullet, transform.position, Quaternion.identity);
        }
    }
}
