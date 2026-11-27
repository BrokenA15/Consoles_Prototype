using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "MeleeLimpiador", menuName = "Habilidades/6. Melee Limpiador")]
public class MeleeLimpiadorSO : HabilidadSO
{
    public GameObject prefabEfectoMelee;
    public float duracionSwing = 0.2f;

    public override IEnumerator Ejecutar(HabilidadesJugador j)
    {
        if (j.scriptDisparo == null || j.scriptDisparo.CurrentWeapon == null)
        {
            yield break;
        }

        if (prefabEfectoMelee == null) yield break;

        Transform puntoDisparo = j.scriptDisparo.transform.Find("ShootPoint");
        if (puntoDisparo == null) puntoDisparo = j.transform;

        // Nace ya rotado en el ángulo inicial (90f) para que el Trail no haga una línea falsa
        Quaternion rotInicial = Quaternion.Euler(0, 0, puntoDisparo.eulerAngles.z + 90f + 180f);
        GameObject efecto = Instantiate(prefabEfectoMelee, puntoDisparo.position, rotInicial, j.transform);
        float tiempo = 0f;

        while (tiempo < duracionSwing)
        {
            if (efecto == null) break;
            tiempo += Time.deltaTime;
            float t = tiempo / duracionSwing;
            float anguloAnimado = Mathf.Lerp(90f, -90f, t);

            efecto.transform.position = puntoDisparo.position;
            efecto.transform.rotation = Quaternion.Euler(0, 0, puntoDisparo.eulerAngles.z + anguloAnimado + 180f);
            yield return null;
        }

        if (efecto != null)
        {
            // Despega el TrailRenderer para que el arco termine de desvanecerse suavemente
            foreach (TrailRenderer trail in efecto.GetComponentsInChildren<TrailRenderer>())
            {
                trail.transform.SetParent(null);
                trail.emitting = false;
                Destroy(trail.gameObject, trail.time + 0.1f);
            }

            // Despega las partículas para que las chispas terminen de apagarse en el agua
            foreach (ParticleSystem ps in efecto.GetComponentsInChildren<ParticleSystem>())
            {
                ps.transform.SetParent(null);
                ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
                Destroy(ps.gameObject, ps.main.startLifetime.constantMax + 0.5f);
            }

            // El sprite y el collider de la espada siguen desapareciendo al instante en 0.2s
            Destroy(efecto);
        }
    }
}