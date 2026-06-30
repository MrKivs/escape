using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTransitionTrigger : MonoBehaviour
{
    [Header("Transition Target")]
    public string targetSceneName = "Maze_1";

    [Header("Effects")]
    public GameObject transitionEffectPrefab;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (transitionEffectPrefab != null)
            {
                Instantiate(transitionEffectPrefab, transform.position, Quaternion.identity);
            }

            // Load the target scene
            SceneManager.LoadScene(targetSceneName);
        }
    }
}
