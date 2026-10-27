using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class AutoConectarNavegacion : MonoBehaviour
{
    private void OnEnable()
    {
        // Se ejecuta automáticamente cada vez que esta lista se prende
        StartCoroutine(ArreglarNavegacion());
    }

    private IEnumerator ArreglarNavegacion()
    {
        // Esperamos un frame para que Unity termine de apagar la lista anterior
        yield return null;

        // transform.parent será tu objeto "Control Rebinding", así incluimos Back y Restaurar
        Transform panelPadre = transform.parent;
        if (panelPadre == null) yield break;

        Selectable[] todosLosBotones = panelPadre.GetComponentsInChildren<Selectable>(false);
        List<Selectable> botonesVisibles = new List<Selectable>();

        foreach (var boton in todosLosBotones)
        {
            if (boton.interactable && boton.gameObject.activeInHierarchy)
            {
                botonesVisibles.Add(boton);
            }
        }

        if (botonesVisibles.Count > 1)
        {
            // Ordenamos estrictamente por altura de arriba hacia abajo
            botonesVisibles.Sort((a, b) => b.transform.position.y.CompareTo(a.transform.position.y));

            // Conectamos todos en círculo (modo Explícito)
            for (int i = 0; i < botonesVisibles.Count; i++)
            {
                Navigation nav = botonesVisibles[i].navigation;
                nav.mode = Navigation.Mode.Explicit;

                nav.selectOnUp = (i == 0) ? botonesVisibles[botonesVisibles.Count - 1] : botonesVisibles[i - 1];
                nav.selectOnDown = (i == botonesVisibles.Count - 1) ? botonesVisibles[0] : botonesVisibles[i + 1];

                botonesVisibles[i].navigation = nav;
            }
        }

        // Obligamos al EventSystem a enfocar el botón más alto (Back)
        if (botonesVisibles.Count > 0 && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(botonesVisibles[0].gameObject);
        }
    }
}