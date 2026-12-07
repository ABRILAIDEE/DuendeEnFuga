using UnityEngine;
using UnityEngine.EventSystems;

// Al pasar el mouse sobre un botón, queda seleccionado (igual que al moverse con teclado o mando).
public class SeleccionarAlPasar : MonoBehaviour, IPointerEnterHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject != gameObject)
        {
            EventSystem.current.SetSelectedGameObject(gameObject);
            AudioJuego.Sonar(Sfx.Boton);
        }
    }
}
