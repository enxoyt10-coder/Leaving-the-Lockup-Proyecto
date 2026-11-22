using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class LimiteDeDecision : MonoBehaviour
{
    private enum Fase { Deteccion, Decision, Captura, Terminada }

    [SerializeField] private EtapaDecisiones etapa;
    [SerializeField] private GameObject panelDecisiones;
    [SerializeField] private GameObject panelDeteccion;
    [SerializeField] private GameObject panelCaptura;
    [SerializeField] private TMP_Text cuentaRegresiva;
    [SerializeField, Min(0f)] private float duracionDeteccion = 0.8f;
    [SerializeField, Min(0.1f)] private float duracionCaptura = 1.5f;

    private const double DuracionDecision = 7.0;
    private Fase fase;
    private double venceEn;
    private int segundosVisibles;

    private void Start()
    {
        fase = Fase.Deteccion;
        panelDecisiones.SetActive(false);
        panelCaptura.SetActive(false);
        cuentaRegresiva.gameObject.SetActive(false);
        panelDeteccion.SetActive(true);
        venceEn = Time.timeAsDouble + duracionDeteccion;
    }

    private void Update()
    {
        double restante = venceEn - Time.timeAsDouble;
        switch (fase)
        {
            case Fase.Deteccion when restante <= 0:
                ComenzarDecision();
                break;
            case Fase.Decision when restante <= 0:
                ComenzarCaptura();
                break;
            case Fase.Decision:
                MostrarSegundos(Mathf.CeilToInt((float)restante));
                break;
            case Fase.Captura when restante <= 0:
                fase = Fase.Terminada;
                panelCaptura.SetActive(false);
                cuentaRegresiva.gameObject.SetActive(false);
                etapa.MostrarDerrotaPorCaptura();
                break;
        }
    }

    internal bool IntentarElegir()
    {
        if (fase != Fase.Decision)
            return false;

        if (Time.timeAsDouble >= venceEn)
        {
            ComenzarCaptura();
            return false;
        }

        fase = Fase.Terminada;
        cuentaRegresiva.gameObject.SetActive(false);
        return true;
    }

    private void ComenzarDecision()
    {
        fase = Fase.Decision;
        venceEn = Time.timeAsDouble + DuracionDecision;
        panelDeteccion.SetActive(false);
        panelDecisiones.SetActive(true);
        MostrarSegundos((int)DuracionDecision);
        cuentaRegresiva.gameObject.SetActive(true);

        Button primeraOpcion = panelDecisiones.GetComponentInChildren<Button>();
        if (EventSystem.current != null && primeraOpcion != null)
            EventSystem.current.SetSelectedGameObject(primeraOpcion.gameObject);
    }

    private void ComenzarCaptura()
    {
        fase = Fase.Captura;
        venceEn = Time.timeAsDouble + duracionCaptura;
        MostrarSegundos(0);
        panelDecisiones.SetActive(false);
        panelCaptura.SetActive(true);
    }

    private void MostrarSegundos(int segundos)
    {
        if (segundosVisibles == segundos)
            return;

        segundosVisibles = segundos;
        cuentaRegresiva.text = segundos.ToString();
    }
}
