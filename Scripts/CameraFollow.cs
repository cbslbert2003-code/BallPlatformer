using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 5f, -7f);
    public float followSpeed = 5f;
    public float rotationSpeed = 2f;

    private Vector3 currentVelocity;

    void LateUpdate()
    {
        if (target == null)
        {
            // Caută automat player-ul dacă target nu este setat
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
            else return;
        }

        // Poziția țintă a camerei
        Vector3 targetPosition = target.position + offset;
        
        // Follow cu smooth
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, followSpeed * Time.deltaTime);

        // Uită-te către player
        Vector3 directionToTarget = target.position - transform.position;
        Quaternion targetRotation = Quaternion.LookRotation(directionToTarget, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    // Funcție publică pentru a seta target-ul din exterior
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
}