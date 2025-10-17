using UnityEngine;

public class PowerUp : MonoBehaviour
{
    [Header("PowerUp Settings")]
    public float rotationSpeed = 90f;
    public float bobSpeed = 2f;
    public float bobHeight = 0.5f;
    public float multiplierAmount = 2f;
    public float duration = 5f;

    [Header("Effects")]
    public ParticleSystem collectEffect;

    private Vector3 startPosition;
    private bool isCollected = false;

    private void Start()
    {
        startPosition = transform.position;
        
        // Asigură-te că există un collider
        if (GetComponent<Collider>() == null)
        {
            gameObject.AddComponent<SphereCollider>();
            GetComponent<SphereCollider>().isTrigger = true;
        }
    }

    private void Update()
    {
        if (isCollected) return;

        // Rotație
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime, Space.World);

        // Mișcare de fluturare (bob)
        float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player"))
        {
            CollectPowerUp();
        }
    }

    private void CollectPowerUp()
    {
        isCollected = true;

        // Aplică efectul power-up
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ActivateMultiplier(multiplierAmount, duration);
        }

        // Efecte vizuale
        if (collectEffect != null)
        {
            ParticleSystem effect = Instantiate(collectEffect, transform.position, Quaternion.identity);
            effect.Play();
            Destroy(effect.gameObject, 2f);
        }

        // Dezactivează sau distruge power-up-ul
        gameObject.SetActive(false);

        // Opțional: folosește object pooling
        if (ObjectPool.Instance != null)
        {
            ObjectPool.Instance.ReturnToPool("PowerUp", gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Reset la reactivare
    private void OnEnable()
    {
        isCollected = false;
        if (startPosition != Vector3.zero)
        {
            transform.position = startPosition;
        }
    }
}