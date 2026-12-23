using UnityEngine;

public class BoxZone : MonoBehaviour
{
    public string boxName; // Set a unique name in the Inspector (e.g., "Town1")

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log($"Player entered: {boxName}");
            SoundEffectManager.PlayTrack(boxName);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log($"Player exited: {boxName}");
            SoundEffectManager.Stop(boxName);
        }
    }
}
