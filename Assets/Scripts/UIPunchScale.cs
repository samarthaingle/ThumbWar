using UnityEngine;
using System.Collections;

public class UIPunchScale : MonoBehaviour
{
    [Header("Punch Settings")]
    public float punchScale = 1.3f;
    public float punchDuration = 0.15f;

    Vector3 baseScale;
    Coroutine punchRoutine;

    void Awake()
    {
        baseScale = transform.localScale;
    }

    public void Punch()
    {
        if (punchRoutine != null)
            StopCoroutine(punchRoutine);

        punchRoutine = StartCoroutine(PunchRoutine());
    }

    IEnumerator PunchRoutine()
    {
        Vector3 targetScale = baseScale * punchScale;

        // Instant pop
        transform.localScale = targetScale;

        float t = 0f;
        while (t < punchDuration)
        {
            t += Time.deltaTime;
            float n = t / punchDuration;

            // Smooth return
            transform.localScale = Vector3.Lerp(targetScale, baseScale, n);
            yield return null;
        }

        transform.localScale = baseScale;
        punchRoutine = null;
    }
}
