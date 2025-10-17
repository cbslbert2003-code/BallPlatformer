using UnityEngine;

public class ScoreCollectible : MonoBehaviour
{
    [Header("Score Settings")]
    public int scoreValue = 1;
    public float rotationSpeed = 100f;
    public float floatHeight = 0.5f;
    public float floatSpeed = 2f;

    [Header("Effects")]
    public ParticleSystem collectEffect;
    public AudioClip collectSound;

    private Vector3 startPosition;
    private bool isCollected = false;

    void Start()
    {
        startPosition = transform.position;
        
        // Asigură collider trigger
        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            collider.isTrigger = true;
        }
        else
        {
            gameObject.AddComponent<SphereCollider>().isTrigger = true;
        }
    }

    void Update()
    {
        if (isCollected) return;

        // Rotație
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime, Space.World);

        // Fluturare
        float newY = startPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    void OnTriggerEnter(Collider other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player"))
        {
            CollectScore();
        }
    }

    void CollectScore()
    {
        isCollected = true;

        // Adaugă scor
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(scoreValue);
            Debug.Log($"Scor colectat: +{scoreValue}");
        }

        // Efecte vizuale
        if (collectEffect != null)
        {
            ParticleSystem effect = Instantiate(collectEffect, transform.position, Quaternion.identity);
            effect.Play();
            Destroy(effect.gameObject, 2f);
        }

        // Sunet (opțional)
        // if (collectSound != null) AudioSource.PlayClipAtPoint(collectSound, transform.position);

        // Dezactivează
        gameObject.SetActive(false);

        // Folosește Object Pool dacă există
        if (ObjectPool.Instance != null)
        {
            ObjectPool.Instance.ReturnToPool("Score", gameObject);
        }
    }

    void OnEnable()
    {
        isCollected = false;
        if (startPosition != Vector3.zero)
        {
            transform.position = startPosition;
        }
    }
}