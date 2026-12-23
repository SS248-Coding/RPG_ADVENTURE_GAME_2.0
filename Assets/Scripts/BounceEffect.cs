using System.Collections;
using UnityEngine;

public class BounceEffect : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float bounceHeight = 0.3f;
    public float bounceDuration = 0.4f;
    public int bounceCount = 2;

    public void StartBounce()
    {
        StartCoroutine(BounceCoroutine());

    }

    private IEnumerator BounceCoroutine()
    {
        Vector3 originalPosition = transform.localPosition;

        float localHeight = bounceHeight;
        float localDuration = bounceDuration;

        for (int i = 0; i < bounceCount; i++)
        {
            float elapsedTime = 0f;

            while (elapsedTime < bounceDuration)
            {
                float yOffset = Mathf.Sin((elapsedTime / bounceDuration) * Mathf.PI) * bounceHeight;
                transform.localPosition = originalPosition + new Vector3(0, yOffset, 0);
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            transform.localPosition = originalPosition; // Reset to original position after each bounce
        }

    }
}
