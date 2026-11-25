using System.Collections;
using UnityEngine;

public abstract class HabilidadSO : ScriptableObject
{
    [Header("Datos Generales")]
    public string LocalizationAbilityKey;
    public string nombreHabilidad;
    public float tiempoRecarga;
    public Sprite abilityIcon;
    public AudioClip abilitySound;

    [Header("Feedback Visual")]
    public ParticleSystem prefabParticulas;

    public abstract IEnumerator Ejecutar(HabilidadesJugador jugador);

    protected ParticleSystem LanzarParticulas(Transform objetivo, bool seguirJugador = true, Quaternion? rotacion = null)
    {
        if (prefabParticulas == null)
        {
            Debug.LogWarning($"[{name}] prefabParticulas está vacío en el ScriptableObject.");
            return null;
        }
        if (objetivo == null) return null;

        Quaternion rot = rotacion ?? Quaternion.identity;
        ParticleSystem ps = seguirJugador
            ? Instantiate(prefabParticulas, objetivo.position, rot, objetivo)
            : Instantiate(prefabParticulas, objetivo.position, rot);

        ps.Play();
        return ps;
    }

    protected ParticleSystem LanzarParticulasEnPosicion(Vector3 posicion, Quaternion? rotacion = null)
    {
        if (prefabParticulas == null)
        {
            Debug.LogWarning($"[{name}] prefabParticulas está vacío en el ScriptableObject.");
            return null;
        }

        Quaternion rot = rotacion ?? Quaternion.identity;
        ParticleSystem ps = Instantiate(prefabParticulas, posicion, rot);
        ps.Play();
        Destroy(ps.gameObject, ps.main.duration + ps.main.startLifetime.constantMax + 0.5f);
        return ps;
    }

    protected void DetenerParticulas(ParticleSystem ps)
    {
        if (ps == null) return;

        ps.transform.SetParent(null);
        ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        Destroy(ps.gameObject, ps.main.startLifetime.constantMax + 0.5f);
    }
}