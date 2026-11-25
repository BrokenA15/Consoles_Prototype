
using UnityEngine;
using UnityEngine.UI;

public class SliderBubbleEffect : MonoBehaviour
{
    public Slider slider;
    public ParticleSystem bubbles;
    public RectTransform handle;

    [Header("Configuracion")]
    [Tooltip("Cantidad de particulas por unidad de progreso")]
    public float particlesPerUnit = 100f;

    [Tooltip("Maximo de particulas por emision")]
    public int maxParticlesPerEmission = 8;

    private float previousValue;
    private float particleAccumulator;

    void OnEnable()
    {
        if (slider != null)
        {
            previousValue = slider.value;

            slider.onValueChanged.AddListener(OnSliderChanged);
        }

        particleAccumulator = 0f;
    }

    void OnDisable()
    {
        if (slider != null)
            slider.onValueChanged.RemoveListener(OnSliderChanged);

        StopAndClear();
    }

    void OnSliderChanged(float currentValue)
    {
        if (bubbles == null || handle == null)
            return;

        float movement = Mathf.Abs(currentValue - previousValue);

        if (movement > 0.0001f)
        {
            particleAccumulator += movement * particlesPerUnit;

            int amount = Mathf.FloorToInt(particleAccumulator);

            if (amount > 0)
            {
                amount = Mathf.Min(amount, maxParticlesPerEmission);

                EmitBubbles(amount);

                particleAccumulator -= amount;
            }
        }

        previousValue = currentValue;
    }

    void EmitBubbles(int amount)
    {
        bubbles.transform.position = handle.position;

        if (!bubbles.gameObject.activeInHierarchy)
            bubbles.gameObject.SetActive(true);

        if (!bubbles.isPlaying)
            bubbles.Play();

        bubbles.Emit(amount);
    }

    public void StopAndClear()
    {
        if (bubbles != null)
        {
            bubbles.Stop(
                true,
                ParticleSystemStopBehavior.StopEmittingAndClear
            );
        }

        particleAccumulator = 0f;
    }
}
