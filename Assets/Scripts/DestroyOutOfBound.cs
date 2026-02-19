using System;
using UnityEngine;

public class DestroyOutOfBound : MonoBehaviour
{
    // // [1] declare a private float variable to store the top bound
    // private float topBound = 30;
    // private float lowerBound = -10;
    //
    // // Update is called once per frame
    // void Update()
    // {
    //     
    //     
    //     
    //     
    //     // [2] if the object goes out of the top bound
    //     if (transform.position.z > topBound)
    //     {
    //         // [3] destroy the object
    //         Destroy(gameObject);
    //     }
    //     else if (transform.position.z < lowerBound)
    //     {
    //         Destroy(gameObject);
    //     }
    // }

    public float offset = 2;
    private float zRange;

    private void Awake()
    {
        zRange = Camera.main.orthographicSize * Camera.main.aspect + offset;
        
    }

    private void Update()
    {
        if (transform.position.z > zRange)
        {
            Destroy(gameObject);
            
        }

        if (transform.position.z < -zRange)
        {
            Destroy(gameObject);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.darkRed;
        Gizmos.DrawLine(new Vector3(transform.position.x,transform.position.y,-zRange),new Vector3(transform.position.x,transform.position.y,zRange));
    }
}
