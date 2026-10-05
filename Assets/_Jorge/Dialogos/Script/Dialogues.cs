using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.Events;

public class Dialogues : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float textSpeed;

    [Header("Controles")]
    [Tooltip("Arrastra aquí tu Action de saltar diálogo")]
    public InputActionReference saltarDialogoAction;

    [Header("Eventos")]
    [Tooltip("¿Qué debe pasar cuando este diálogo termine?")]
    public UnityEvent eventoAlTerminar;

    private int index;
    private MovimientoJugador jugadorBloqueado;

    private void OnEnable()
    {
        if (saltarDialogoAction != null && saltarDialogoAction.action != null)
        {
            saltarDialogoAction.action.Enable();
            saltarDialogoAction.action.started += AlPresionarBoton;
        }
    }

    private void OnDisable()
    {
        if (saltarDialogoAction != null && saltarDialogoAction.action != null)
        {
            saltarDialogoAction.action.started -= AlPresionarBoton;
            saltarDialogoAction.action.Disable();
        }
    }

    private void AlPresionarBoton(InputAction.CallbackContext ctx)
    {
        if (textComponent.text == lines[index])
        {
            NextLine();
        }
        else
        {
            StopAllCoroutines();
            textComponent.text = lines[index];
        }
    }

    public void ActivarDialogo(MovimientoJugador jugador)
    {
        gameObject.SetActive(true); // Forzamos que se encienda

        jugadorBloqueado = jugador;

        if (jugadorBloqueado != null)
        {
            jugadorBloqueado.puedeMoverse = false;
            jugadorBloqueado.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }

        textComponent.text = string.Empty;
        index = 0;
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        foreach (char c in lines[index].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            textComponent.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            if (jugadorBloqueado != null)
            {
                jugadorBloqueado.puedeMoverse = true;
            }

            gameObject.SetActive(false);
            eventoAlTerminar?.Invoke(); // Avisa que el diálogo terminó
        }
    }
}