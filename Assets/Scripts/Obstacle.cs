using System.Collections;
using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public enum ObstacleType { InstantGameOver, Stumble }

    [Header("Obstacle Type")]
    public ObstacleType type = ObstacleType.InstantGameOver;

    [Header("Stumble Settings")]
    public float slowdownMultiplier = 0.5f;
    public float slowdownDuration = 1.5f;

    [Header("Effects")]
    public GameObject crashEffectPrefab;
    public AudioClip crashSound;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null)
            {
                // Invincibility power-up bypasses obstacles
                if (player.IsInvincible())
                {
                    // Optionally destroy the obstacle or do nothing
                    Destroy(gameObject);
                    return;
                }

                HandlePlayerHit(player);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerMovement player = collision.gameObject.GetComponent<PlayerMovement>();
            if (player != null)
            {
                if (player.IsInvincible())
                {
                    Destroy(gameObject);
                    return;
                }

                HandlePlayerHit(player);
            }
        }
    }

    private void HandlePlayerHit(PlayerMovement player)
    {
        // Play effects
        if (crashEffectPrefab != null)
        {
            Instantiate(crashEffectPrefab, transform.position, Quaternion.identity);
        }

        if (crashSound != null)
        {
            AudioSource.PlayClipAtPoint(crashSound, transform.position);
        }

        if (type == ObstacleType.InstantGameOver)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.GameOver("Crashed into an obstacle!");
            }
        }
        else if (type == ObstacleType.Stumble)
        {
            StartCoroutine(ApplyStumble(player));
        }
    }

    private IEnumerator ApplyStumble(PlayerMovement player)
    {
        // Disable collider so we don't hit it again
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        MeshRenderer mr = GetComponent<MeshRenderer>();
        if (mr != null) mr.enabled = false;

        // Apply slowdown
        player.ApplySpeedMultiplier(slowdownMultiplier);

        // Wait
        yield return new WaitForSeconds(slowdownDuration);

        // Restore speed
        player.ApplySpeedMultiplier(1f);

        Destroy(gameObject);
    }
}
