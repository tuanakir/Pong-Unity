using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RacketPlayer1 : MonoBehaviour
{
    public float movementSpeed; // Racket speed

    private void FixedUpdate()
    {
        float v = Input.GetAxisRaw("Vertical");

        this.gameObject.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, v) * movementSpeed;
    }

}
