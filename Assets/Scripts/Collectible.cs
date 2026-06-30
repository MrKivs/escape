using UnityEngine;

public class Collectible : MonoBehaviour
{
    [Header("Settings")]
    public int scoreValue = 1;
    public float rotationSpeed = 100f;
    public float floatAmplitude = 0.5f;
    public float floatFrequency = 2f;

    [Header("Effects")]
    public GameObject collectEffectPrefab;
    public AudioClip collectSound;

    private Vector3 startPos;
    private GameObject playerObj;
    private PlayerMovement playerMovement;

    void Start()
    {
        startPos = transform.position;
        playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerMovement = playerObj.GetComponent<PlayerMovement>();
        }
    }

    void Update()
    {
        // Rotate the collectible
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);

        // Check for magnet pull
        if (playerObj != null && playerMovement != null && playerMovement.IsMagnetActive())
        {
            float distance = Vector3.Distance(transform.position, playerObj.transform.position);
            if (distance <= playerMovement.magnetRadius)
            {
                // Pull towards the player's position
                transform.position = Vector3.MoveTowards(transform.position, playerObj.transform.position, playerMovement.magnetPullSpeed * Time.deltaTime);
                // Update startPos so it doesn't snap back if magnet expires
                startPos = transform.position;
                return;
            }
        }

        // Bob up and down
        Vector3 newPos = startPos;
        newPos.y += Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = newPos;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }

    private void Collect()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddMango(scoreValue);
        }

        if (collectEffectPrefab != null)
        {
            Instantiate(collectEffectPrefab, transform.position, Quaternion.identity);
        }

        if (collectSound != null)
        {
            AudioSource.PlayClipAtPoint(collectSound, transform.position);
        }

        Destroy(gameObject);
    }
}
