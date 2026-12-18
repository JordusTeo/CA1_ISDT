using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class DamageVignette : MonoBehaviour
{
    public static DamageVignette Instance { get; private set;}

    [SerializeField] private Volume volume;
    [SerializeField] private float maxIntensity = 0.5f;
    [SerializeField] private float fadeInTime = 0.05f;
    [SerializeField] private float fadeOutTime = 0.6f;

    private Vignette vignette;
    private Coroutine routine;


        void Awake()
    {
        Instance = this;
        if (volume == null) volume = GetComponent<Volume>();
        if (!volume.profile.TryGet(out vignette))
            Debug.LogError("Add a Vignette override to the Volume profile.");
        else
            vignette.intensity.Override(0f);
    }

    // Call this function from wherever the enemy takes damage
    // The enemy TakeDamage function
    public void Flash()
    {
        if (vignette == null) return;
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(FlashRoutine());
    }

        private IEnumerator FlashRoutine()
    {
        yield return Fade(0f, maxIntensity, fadeInTime);
        yield return Fade(maxIntensity, 0f, fadeOutTime);
        routine = null;
    }

    private IEnumerator Fade(float from, float to, float time)
    {
        for (float t = 0; t < time; t += Time.deltaTime)
        {
            vignette.intensity.value = Mathf.Lerp(from, to, t / time);
            yield return null;
        }
        vignette.intensity.value = to;
    }
}
