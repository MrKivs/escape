using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public Vector3 offset = new Vector3(0f, 4f, -7f);
    public float smoothSpeed = 10f;
    public float rotationSmoothSpeed = 10f;

    // LateUpdate runs once per frame, strictly AFTER all other updates (like physics) finish
    void LateUpdate()
    {
        if (player == null) return;

        bool isMazeMode = (GameManager.Instance != null && GameManager.Instance.currentMode == GameManager.GameMode.Maze);

        if (isMazeMode)
        {
            // In Maze Mode, we need to respect the player's rotation so the camera is always behind them
            Vector3 targetPosition = player.position + player.TransformDirection(offset);
            
            // Smoothly move the camera
            transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);

            // Smoothly rotate the camera to look in the same direction as the player
            // But we want to look slightly down, so we keep the original offset pitch logic or just look at player
            Quaternion targetRotation = Quaternion.LookRotation(player.position + Vector3.up * 2f - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSmoothSpeed * Time.deltaTime);
        }
        else
        {
            // Endless Mode: Lock X to 0 to stay centered on the track, track Y and Z dynamically
            Vector3 targetPosition = new Vector3(
                0f, 
                player.position.y + offset.y, 
                player.position.z + offset.z
            );

            transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
            
            // Keep rotation fixed in endless mode
            transform.rotation = Quaternion.Euler(20f, 0f, 0f); // Default looking slightly down
        }
    }
}