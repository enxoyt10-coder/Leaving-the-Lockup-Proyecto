using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class EtapaDecisiones : MonoBehaviour
{
    private enum Resultado
    {
        Derrota,
        Escena,
        Victoria
    }

    [Serializable]
    private sealed class Decision
    {
        public string id;
        public Resultado resultado;
        public string destino;
        public string mensaje;
    }

    [SerializeField] private GameObject panelDecisiones;
    [SerializeField] private GameObject panelResultado;
    [SerializeField] private Text tituloResultado;
    [SerializeField] private Text mensajeResultado;
    [SerializeField] private GameObject botonReintentar;
    [SerializeField] private LimiteDeDecision limite;
    [SerializeField] private Decision[] decisiones;

    private bool resuelta;

    public void Elegir(int indice)
    {
        if (resuelta || !panelDecisiones.activeInHierarchy || indice < 0 || indice >= decisiones.Length)
            return;

        if (limite != null && !limite.IntentarElegir())
            return;

        Decision decision = decisiones[indice];
        switch (decision.resultado)
        {
            case Resultado.Escena:
                SceneManager.LoadScene(decision.destino);
                resuelta = true;
                panelDecisiones.SetActive(false);
                break;
            case Resultado.Victoria:
                MostrarResultado("Escapaste", decision.mensaje, false);
                break;
            case Resultado.Derrota:
                MostrarResultado("Derrota", decision.mensaje, true);
                break;
        }
    }

    public void Reintentar()
    {
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("menuPrincipal");
    }

    internal void MostrarDerrotaPorCaptura()
    {
        if (!resuelta)
            MostrarResultado("Derrota", "El guardia te capturó antes de que pudieras escapar.", true);
    }

    private void MostrarResultado(string titulo, string mensaje, bool permitirReintento)
    {
        resuelta = true;
        panelDecisiones.SetActive(false);
        tituloResultado.text = titulo;
        mensajeResultado.text = mensaje;
        botonReintentar.SetActive(permitirReintento);
        panelResultado.SetActive(true);
    }
}
