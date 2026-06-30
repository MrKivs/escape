using System.Collections;
using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public enum PowerUpType { SpeedBoost, Invincibility, Magnet }
    
    [Header("Settings")]
    public PowerUpType type = PowerUpType.SpeedBoost;
    public float duration = 5f;
    public float rotationSpeed = 100f;
    public float floatAmplitude = 0.5f;
    public float floatFrequency = 2f;

    [Header("Effects")]
    public GameObject collectEffectPrefab;
    public AudioClip collectSound;

    private Vector3 startPos;
    private bool isCollected = false;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (isCollected) return;

        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);
        
        Vector3 newPos = startPos;
        newPos.y += Mathf.Sin(Time.time * floatFrequency) * floatAmplitude;
        transform.position = newPos;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player"))
        {
            PlayerMovement playerMovement = other.GetComponent<PlayerMovement>();
            if (playerMovement != null)
            {
                StartCoroutine(ApplyPowerUp(playerMovement));
            }
        }
    }

    private IEnumerator ApplyPowerUp(PlayerMovement player)
    {
        isCollected = true;

        // Hide visuals and disable collider so it can't be collected again
        GetComponent<MeshRenderer>().enabled = false;
        GetComponent<Collider>().enabled = false;

        if (collectEffectPrefab != null)
        {
            Instantiate(collectEffectPrefab, transform.position, Quaternion.identity);
        }

        if (collectSound != null)
        {
            AudioSource.PlayClipAtPoint(collectSound, transform.position);
        }

        // Apply effect
        switch (type)
        {
            case PowerUpType.SpeedBoost:
                player.ApplySpeedMultiplier(2f);
                break;
            case PowerUpType.Invincibility:
                player.SetInvincible(true);
                break;
            case PowerUpType.Magnet:
                player.SetMagnetActive(true);
                break;
        }

        // Wait for duration
        yield return new WaitForSeconds(duration);

        // Remove effect
        switch (type)
        {
            case PowerUpType.SpeedBoost:
                player.ApplySpeedMultiplier(1f);
                break;
            case PowerUpType.Invincibility:
                player.SetInvincible(false);
                break;
            case PowerUpType.Magnet:
                player.SetMagnetActive(false);
                break;
        }

        Destroy(gameObject);
    }
}
