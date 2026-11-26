using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LeavingTheLockup.Coleccionables
{
    public sealed class RecogerColeccionable : MonoBehaviour
    {
        [SerializeField] private AccesorioCosmetico accesorio;
        [SerializeField] private GameObject ventanaInteraccion;
        [SerializeField] private GameObject gorroColgado;
        [SerializeField] private SpriteRenderer gorroVisual;
        [SerializeField] private Button zonaRecogida;
        [SerializeField] private CanvasGroup aviso;
        [SerializeField] private TMP_Text nombreAviso;
        [SerializeField] private Camera camara;

        private Coroutine animacion;
        private bool elevando;

        private void OnEnable()
        {
            zonaRecogida.onClick.AddListener(Recoger);
            ProgresoColeccionables.Cambio += Actualizar;
            aviso.alpha = 0;
            Actualizar();
        }

        private void OnDisable()
        {
            zonaRecogida.onClick.RemoveListener(Recoger);
            ProgresoColeccionables.Cambio -= Actualizar;
            if (animacion != null)
            {
                StopCoroutine(animacion);
                animacion = null;
                elevando = false;
            }
        }

        private void LateUpdate() => Actualizar();

        private void Actualizar()
        {
            bool hallado = ProgresoColeccionables.Desbloqueado(accesorio);
            bool animando = elevando;
            gorroColgado.SetActive(!hallado || animando);
            bool disponible = !hallado && ventanaInteraccion.activeInHierarchy;
            zonaRecogida.interactable = disponible;
            zonaRecogida.gameObject.SetActive(disponible);
            if (!disponible)
                return;

            var zona = (RectTransform)zonaRecogida.transform;
            var padre = (RectTransform)zona.parent;
            var limites = gorroVisual.bounds;
            Vector2 inferior = camara.WorldToScreenPoint(limites.min);
            Vector2 superior = camara.WorldToScreenPoint(limites.max);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(padre, inferior, null, out var localInferior);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(padre, superior, null, out var localSuperior);
            zona.anchoredPosition = (localInferior + localSuperior) * .5f;
            zona.sizeDelta = localSuperior - localInferior + new Vector2(16, 12);
        }

        private void Recoger()
        {
            if (!ventanaInteraccion.activeInHierarchy || ProgresoColeccionables.Desbloqueado(accesorio))
                return;

            nombreAviso.text = accesorio.Nombre;
            animacion = StartCoroutine(MostrarAviso());
            if (!ProgresoColeccionables.Desbloquear(accesorio))
            {
                StopCoroutine(animacion);
                animacion = null;
                elevando = false;
            }
        }

        private IEnumerator MostrarAviso()
        {
            elevando = true;
            Transform visual = gorroVisual.transform;
            Vector3 origen = visual.localPosition;
            Color tinte = gorroVisual.color;
            float t = 0;
            while (t < .24f)
            {
                yield return null;
                t += Time.unscaledDeltaTime;
                float avance = Mathf.Clamp01(t / .24f);
                visual.localPosition = origen + Vector3.up * (.20f * avance);
                gorroVisual.color = new Color(tinte.r, tinte.g, tinte.b, tinte.a * (1 - avance));
                aviso.alpha = avance;
            }

            elevando = false;
            gorroColgado.SetActive(false);
            visual.localPosition = origen;
            gorroVisual.color = tinte;
            yield return new WaitForSecondsRealtime(2.05f);
            float salida = .25f;
            while (salida > 0)
            {
                yield return null;
                salida -= Time.unscaledDeltaTime;
                aviso.alpha = Mathf.Clamp01(salida / .25f);
            }
            aviso.alpha = 0;
            animacion = null;
        }
    }
}
