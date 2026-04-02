using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonController : MonoBehaviour
{
    
    public Rigidbody rigidbody;
    public GameObject cannonballPrefab;
    public float cannonballSpeed = 20f;
    public float fireCooldown = 1f;
    private float lastFireTime = -Mathf.Infinity;

    public Transform barrelPivot; // tilts up/down (pitch)

    void Update()
    {
        if (Input.GetAxis("Jump") > 0)
        {
            FireCannon();
        }
    }


    public float rotationSpeed = 50f;
    public float minPitch = -45f;
    public float maxPitch = 45f;

    private float currentPitch = 0f;

    void FixedUpdate()
    {
        float h = Input.GetAxis("CannonHorizontal");
        float v = Input.GetAxis("CannonVertical");

        // Rotate base (yaw)
        transform.Rotate(Vector3.up, h * rotationSpeed * Time.fixedDeltaTime);

        // Adjust pitch
        currentPitch -= v * rotationSpeed * Time.fixedDeltaTime;
        currentPitch = Mathf.Clamp(currentPitch, minPitch, maxPitch);

        // Apply pitch ONLY to barrel
        Vector3 angles = barrelPivot.localEulerAngles;
        angles.x = currentPitch;
        barrelPivot.localEulerAngles = angles;
    }

    public void FireCannon()
    {
        if (Time.time < lastFireTime + fireCooldown) return;

        GameObject cannonball = Instantiate(cannonballPrefab, transform.position, transform.rotation);
        Rigidbody cbRigidbody = cannonball.GetComponent<Rigidbody>();
        cbRigidbody.velocity = barrelPivot.transform.forward * cannonballSpeed;
        cbRigidbody.velocity += rigidbody.velocity;

        lastFireTime = Time.time;
    }
}
