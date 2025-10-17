using UnityEngine;

public class Platform : MonoBehaviour
{
    [Header("Platform Settings")]
    public float deactivateDelay = 3f;
    public int scoreValue = 10;

    private bool hasBeenStepped = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && !hasBeenStepped)
        {
            hasBeenStepped = true;
            
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.AddPlatformScore();
            }

            Invoke(nameof(DeactivatePlatform), deactivateDelay);
        }
    }

    private void OnEnable()
    {
        hasBeenStepped = false;
    }

    private void OnDisable()
    {
        CancelInvoke();
    }

    private void DeactivatePlatform()
    {
        gameObject.SetActive(false);
        
        if (ObjectPool.Instance != null)
        {
            ObjectPool.Instance.ReturnToPool("Platform", gameObject);
        }
    }

    public void ResetPlatform()
    {
        hasBeenStepped = false;
        CancelInvoke();
    }
}