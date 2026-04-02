using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BoatFollowCamera : MonoBehaviour
{
    // Start is called before the first frame update
   public Transform target;
   public Transform goalPosition;
   public float smoothSpeed = 1f;

   void LateUpdate()
    {
        Vector3 delta = goalPosition.position - transform.position;
        float distanceMultiplier = delta.x * delta.x + delta.y * delta.y + delta.z * delta.z;
        float adjustedSpeed = smoothSpeed * distanceMultiplier;
        transform.position = Vector3.MoveTowards(transform.position, new Vector3(goalPosition.transform.position.x, Mathf.Max(1f, target.transform.position.y, goalPosition.transform.position.y), goalPosition.transform.position.z), adjustedSpeed * Time.deltaTime);
        transform.LookAt(target);
    }
}
