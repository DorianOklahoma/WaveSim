using UnityEngine;

public class RowBoatController : MonoBehaviour
{
    [Header("References")]
    public Rigidbody rigidbody;
    public Animator leftOarAnimator;
    public Animator rightOarAnimator;

    [Header("Movement")]
    public float thrustForce = 10f;
    public float turnTorque = 10f;
    public float maxSpeed = 12f;
    public float rowInterval = 0.5f;   // time between rows while holding

    private float leftCooldown = 0f;
    private float rightCooldown = 0f;

    void Awake()
    {
        if (rigidbody == null) rigidbody = GetComponent<Rigidbody>();
        if (leftOarAnimator == null) leftOarAnimator = transform.Find("shovel_2")?.GetComponent<Animator>();
        if (rightOarAnimator == null) rightOarAnimator = transform.Find("shovel_1")?.GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        // Decrease cooldowns every frame
        leftCooldown -= Time.fixedDeltaTime;
        rightCooldown -= Time.fixedDeltaTime;

        // LEFT OAR (A)
        if (Input.GetKey(KeyCode.A) && leftCooldown <= 0f)
        {
            if (!leftOarAnimator.GetCurrentAnimatorStateInfo(0).IsName("RowLeft"))
                leftOarAnimator.SetTrigger("RowLeft");

            rigidbody.AddForce(transform.forward * thrustForce, ForceMode.Force);
            rigidbody.AddTorque(transform.up * turnTorque, ForceMode.Force);

            leftCooldown = rowInterval;   // start next cooldown
        }

        // RIGHT OAR (D)
        if (Input.GetKey(KeyCode.D) && rightCooldown <= 0f)
        {
            if (!rightOarAnimator.GetCurrentAnimatorStateInfo(0).IsName("RowRight"))
                rightOarAnimator.SetTrigger("RowRight");

            rigidbody.AddForce(transform.forward * thrustForce, ForceMode.Force);
            rigidbody.AddTorque(transform.up * -turnTorque, ForceMode.Force);

            rightCooldown = rowInterval;
        }

        // Clamp max speed
        if (rigidbody.velocity.magnitude > maxSpeed)
        {
            rigidbody.velocity = rigidbody.velocity.normalized * maxSpeed;
        }
    }
}