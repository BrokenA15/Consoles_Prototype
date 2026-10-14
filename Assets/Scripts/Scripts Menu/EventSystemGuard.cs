using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EventSystemGuard : MonoBehaviour
{
    [SerializeField] private Button defaultSelectedButton;

    private void Update()
    {
        if (EventSystem.current == null) return;

        if (EventSystem.current.currentSelectedGameObject == null)
        {
            if (defaultSelectedButton != null && defaultSelectedButton.gameObject.activeInHierarchy)
            {
                EventSystem.current.SetSelectedGameObject(defaultSelectedButton.gameObject);
            }
        }
    }

    public void UpdateDefaultButton(Button newButton)
    {
        defaultSelectedButton = newButton;
        if (defaultSelectedButton != null && EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(defaultSelectedButton.gameObject);
        }
    }
}