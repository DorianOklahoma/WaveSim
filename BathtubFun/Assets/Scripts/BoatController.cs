using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BoatController : MonoBehaviour
{
    public Rigidbody rigidbody;
    public float thrustForce = 10f;
    public float turnTorque = 10f;
    public float maxSpeed = 12f;
    public GameObject cannon;

    void Awake()
    {
        if (rigidbody) rigidbody = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float v = Input.GetAxis("Vertical");
        float h = Input.GetAxis("Horizontal");

        rigidbody.AddForce(transform.forward * v * thrustForce);
        rigidbody.AddTorque(transform.up * h * turnTorque);
    }
}
