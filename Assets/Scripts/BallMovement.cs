using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallMovement : MonoBehaviour
{
    public float movementSpeed; // Ball movement speed
    public float extraSpeedPerHit; // Added speed to the Ball after each hit by rackets
    public float maxExtraSpeed; // Maximum Ball speed
    int hitCounter = 0; // Ball hit counter

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(this.StartBall());
    }

    void PositionBall(bool isStartingPlayer1)
    {
        this.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(0, 0);

        if (isStartingPlayer1)
        {
            this.gameObject.transform.localPosition = new Vector3(-200, 0, 0);
        }
        else
        {
            this.gameObject.transform.localPosition = new Vector3(200, 0, 0);
        }

    }
    public IEnumerator StartBall(bool isStartingPlayer1 = true)
    {
        this.PositionBall(isStartingPlayer1);
        hitCounter = 0;
        yield return new WaitForSeconds(2);
        if (isStartingPlayer1)
            this.MoveBall(new Vector2(-1, 0));
        else
            this.MoveBall(new Vector2(1, 0));
    }
    public void MoveBall(Vector2 dir)
    {
        dir = dir.normalized; // Normalized direction
        float speed = this.movementSpeed + this.hitCounter * this.extraSpeedPerHit; // final Ball speed
        Rigidbody2D rigid = this.gameObject.GetComponent<Rigidbody2D>(); // RigidBody2D component of the Ball
        rigid.linearVelocity = dir * speed; // Move the Ball using this velocity
    }

    public void IncreaseHitCounter()
    {
        if (this.hitCounter * this.extraSpeedPerHit <= maxExtraSpeed)
            this.hitCounter++;
    }
}
