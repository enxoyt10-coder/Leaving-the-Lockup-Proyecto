using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LeavingTheLockup.UI
{
    [DisallowMultipleComponent]
    public sealed class TarjetaDecision : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
        IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler, ISubmitHandler
    {
        [SerializeField] private Button boton;
        [SerializeField] private RectTransform canvas;
        [SerializeField] private Image ilustracion;
        [SerializeField] private Vector2 centro;
        [SerializeField] private Vector2 tamano;
        [SerializeField] private bool cuadricula;

        private RectTransform rect;
        private bool cursor;
        private bool foco;
        private bool pulsada;
        private float finEnvio;
        private Vector2 ultimaMedida = new Vector2(-1, -1);

        public void Configure(Button button, RectTransform canvasRect, Image icon, Vector2 center, Vector2 size)
        {
            boton = button;
            canvas = canvasRect;
            ilustracion = icon;
            centro = center;
            tamano = size;
            cuadricula = icon != null;
            rect = (RectTransform)transform;
            Ajustar();
        }

        private void OnEnable()
        {
            rect = (RectTransform)transform;
            ultimaMedida = new Vector2(-1, -1);
            Ajustar();
        }

        private void OnDisable()
        {
            cursor = foco = pulsada = false;
            finEnvio = 0;
            if (rect != null && cuadricula)
                rect.localScale = Vector3.one;
        }

        private void Ajustar()
        {
            if (!cuadricula || canvas == null || rect == null)
                return;

            Vector2 medida = canvas.rect.size;
            if (medida == ultimaMedida)
                return;

            ultimaMedida = medida;
            float escala = Mathf.Min(medida.x / 1280f, medida.y / 720f);
            rect.sizeDelta = tamano * escala;
            rect.anchoredPosition = centro * escala;
        }

        private void LateUpdate()
        {
            Ajustar();
            if (boton == null || !cuadricula)
                return;

            bool habilitada = boton.IsInteractable();
            bool activa = habilitada && (foco || cursor);
            float escala = habilitada && (pulsada || Time.unscaledTime < finEnvio) ? .965f : activa ? 1.035f : 1f;
            float suavidad = 1f - Mathf.Exp(-23f * Time.unscaledDeltaTime);
            rect.localScale = Vector3.Lerp(rect.localScale, Vector3.one * escala, suavidad);
            Color color = habilitada ? Color.white : new Color(.60f, .65f, .72f, .52f);
            ilustracion.color = Color.Lerp(ilustracion.color, color, suavidad);
        }

        public void OnPointerEnter(PointerEventData datos) => cursor = true;
        public void OnPointerExit(PointerEventData datos) { cursor = false; pulsada = false; }
        public void OnPointerDown(PointerEventData datos) => pulsada = datos.button == PointerEventData.InputButton.Left;
        public void OnPointerUp(PointerEventData datos) => pulsada = false;
        public void OnSelect(BaseEventData datos) => foco = true;
        public void OnDeselect(BaseEventData datos) => foco = false;
        public void OnSubmit(BaseEventData datos) => finEnvio = Time.unscaledTime + .09f;
    }
}
