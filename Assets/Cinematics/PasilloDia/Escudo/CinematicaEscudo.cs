using UnityEngine;

[DisallowMultipleComponent]
public sealed class CinematicaEscudo : MonoBehaviour
{
    [SerializeField] private GameObject decisiones;
    [SerializeField] private GameObject protagonistaAnterior;
    [SerializeField] private GameObject policiaAnterior;
    [SerializeField] private PantallaDerrota derrota;
    [SerializeField] private Transform pelvis;
    [SerializeField] private Transform hombros;
    [SerializeField] private Transform manoLejana;
    [SerializeField] private Transform manoCercana;
    [SerializeField] private Transform pieLejano;
    [SerializeField] private Transform pieCercano;
    [SerializeField] private Transform apoyoLejano;
    [SerializeField] private Transform apoyoCercano;
    [SerializeField] private SpriteRenderer guanteLejano;
    [SerializeField] private SpriteRenderer guanteCercano;
    [SerializeField] private LineRenderer torso;
    [SerializeField] private LineRenderer brazoLejano;
    [SerializeField] private LineRenderer brazoCercano;
    [SerializeField] private LineRenderer piernaLejana;
    [SerializeField] private LineRenderer piernaCercana;
    [SerializeField] private LineRenderer brazoPolicia;
    [SerializeField] private Transform hombroPolicia;
    [SerializeField] private Transform manoPolicia;
    [SerializeField, Range(0, 1)] private float agarre;

    private bool iniciada;
    private bool terminada;

    private void Awake()
    {
        brazoLejano.positionCount = 7;
        brazoCercano.positionCount = 7;
        piernaLejana.positionCount = 7;
        piernaCercana.positionCount = 7;
        brazoPolicia.positionCount = 7;
    }

    public void Iniciar()
    {
        if (iniciada)
            return;

        iniciada = true;
        decisiones.SetActive(false);
        protagonistaAnterior.SetActive(false);
        policiaAnterior.SetActive(false);
        gameObject.SetActive(true);
    }

    public void TerminarEscudo()
    {
        if (!iniciada || terminada)
            return;

        terminada = true;
        derrota.MostrarDerrota();
    }

    private void LateUpdate()
    {
        Vector3 cerca = Vector3.Lerp(manoCercana.position, apoyoCercano.position, agarre);
        Vector3 lejos = Vector3.Lerp(manoLejana.position, apoyoLejano.position, agarre);
        guanteCercano.transform.position = cerca;
        guanteLejano.transform.position = lejos;

        torso.SetPosition(0, pelvis.position);
        torso.SetPosition(1, hombros.position);
        float escala = Mathf.Abs(pelvis.lossyScale.x);
        DibujarExtremidad(brazoLejano, hombros.position + Vector3.right * (.065f * escala), lejos, .47f * escala, .27f * escala);
        DibujarExtremidad(brazoCercano, hombros.position, cerca, .48f * escala, .29f * escala);
        DibujarExtremidad(piernaLejana, pelvis.position + Vector3.right * (.07f * escala), pieLejano.position, .54f * escala, -.25f * escala);
        DibujarExtremidad(piernaCercana, pelvis.position, pieCercano.position, .55f * escala, -.26f * escala);
        DibujarExtremidad(brazoPolicia, hombroPolicia.position, manoPolicia.position, .69f, -.32f);
    }

    private static void DibujarExtremidad(LineRenderer linea, Vector3 inicio, Vector3 fin, float segmento, float limite)
    {
        Vector2 eje = (Vector2)(fin - inicio);
        float mitad = eje.magnitude * .5f;
        float flexion = Mathf.Sqrt(Mathf.Max(0, segmento * segmento - mitad * mitad));
        float desviacion = Mathf.Min(flexion, Mathf.Abs(limite)) * Mathf.Sign(limite);
        var perpendicular = new Vector2(-eje.y, eje.x).normalized * (desviacion * 1.5f);
        Vector3 control = (inicio + fin) * .5f + (Vector3)perpendicular;

        for (int i = 0; i < linea.positionCount; i++)
        {
            float t = (float)i / (linea.positionCount - 1);
            linea.SetPosition(i, Vector3.Lerp(Vector3.Lerp(inicio, control, t), Vector3.Lerp(control, fin, t), t));
        }
    }
}
