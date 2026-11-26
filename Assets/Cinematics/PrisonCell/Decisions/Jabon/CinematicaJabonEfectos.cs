using UnityEngine;

public sealed class CinematicaJabonEfectos : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Transform botella;
    [SerializeField] private SpriteRenderer fondo;
    [SerializeField] private Camera camara;
    [SerializeField] private float contactoX;
    [SerializeField] private float finRastroX;

    private const float InicioVertido = 4.16f;
    private const float FinVertido = 5.65f;
    private const float CapaCompleta = 5.5f;
    private const float InicioMarcha = 6.72f;
    private const float InicioPasoEntreBarrotes = 8.56f;
    private readonly Sprite[] rejas = new Sprite[2];
    private readonly Transform[] barrotes = new Transform[2];
    private readonly Sprite[] posesRosadas = new Sprite[12];
    private Material material;
    private Material materialCapa;
    private Material materialOriginal;
    private SpriteRenderer personaje;
    private SpriteRenderer cuerpo;
    private LineRenderer cuello;
    private MaterialPropertyBlock cabezaProps;
    private MaterialPropertyBlock cuerpoProps;
    private static readonly int Capa = Shader.PropertyToID("_Capa");
    private static readonly int Corte = Shader.PropertyToID("_Corte");
    private static readonly int Parte = Shader.PropertyToID("_Parte");
    private LineRenderer chorro;
    private LineRenderer[] destellos;
    private Vector3 posicionCamara;
    private float tamanoCamara;
    private bool encuadreGuardado;

    private void Awake()
    {
        personaje = animator.GetComponent<SpriteRenderer>();
        materialOriginal = personaje.sharedMaterial;
        PrepararPosesRosadas();
        var shaderCapa = Resources.Load<Shader>("JabonCapa");
        if (shaderCapa != null)
        {
            cabezaProps = new MaterialPropertyBlock();
            cuerpoProps = new MaterialPropertyBlock();
            materialCapa = new Material(shaderCapa);
            var doble = new GameObject("Cuerpo al otro lado de la reja");
            doble.layer = personaje.gameObject.layer;
            doble.transform.SetParent(personaje.transform, false);
            cuerpo = doble.AddComponent<SpriteRenderer>();
            cuerpo.sharedMaterial = materialCapa;
            cuerpo.sortingLayerID = personaje.sortingLayerID;
            cuerpo.sortingOrder = personaje.sortingOrder;
            cuerpo.enabled = false;
        }

        var shader = Shader.Find("Sprites/Default");
        if (shader != null)
        {
            material = new Material(shader);
            chorro = CrearLinea("Chorro", 9);
            cuello = CrearLinea("Cuello estirado", personaje.sortingOrder - 1);
            destellos = new LineRenderer[5];
            for (int i = 0; i < destellos.Length; i++)
                destellos[i] = CrearLinea("Destello", 12);
        }

        CrearReja(0, new Rect(125, 280, 10, 567));
        CrearReja(1, new Rect(138, 300, 9, 546));
    }

    private void OnEnable()
    {
        if (camara == null || !camara.orthographic)
            return;

        posicionCamara = camara.transform.position;
        tamanoCamara = camara.orthographicSize;
        encuadreGuardado = true;
    }

    private void LateUpdate()
    {
        if (!animator.isInitialized)
            return;

        var estado = animator.GetCurrentAnimatorStateInfo(0);
        float t = Mathf.Clamp01(estado.normalizedTime) * estado.length;
        MostrarPoseRosada(t);
        Vector3 centro = animator.transform.position;
        Vector3 boca = botella.TransformPoint(new Vector3(0, .42f));
        bool vertiendo = t >= InicioVertido && t < FinVertido;
        DibujarChorro(vertiendo, boca, centro, t);
        DibujarCapa(t, centro);
        DibujarDestellos(t, centro);
        for (int i = 0; i < barrotes.Length; i++)
            ColocarReja(barrotes[i], rejas[i].rect.center);
        EncuadrarBarrotes(t);
    }

    private void EncuadrarBarrotes(float t)
    {
        if (!encuadreGuardado)
            return;

        float entrada = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(8.45f, 9.24f, t));
        float salida = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(11.35f, 11.8f, t));
        float enfoque = entrada * (1f - salida);
        float tamano = Mathf.Lerp(tamanoCamara, 3.05f, enfoque);
        float destinoX = Mathf.Max(contactoX + 1.9f, fondo.bounds.min.x + tamano * camara.aspect);
        Vector3 destino = new Vector3(destinoX, .14f, posicionCamara.z);
        camara.orthographicSize = tamano;
        camara.transform.position = Vector3.Lerp(posicionCamara, destino, enfoque);
    }

    private void OnDisable()
    {
        if (cuello != null)
            cuello.enabled = false;
        if (materialCapa != null && personaje != null)
        {
            personaje.sharedMaterial = materialOriginal;
            personaje.SetPropertyBlock(null);
            cuerpo.enabled = false;
        }
        if (!encuadreGuardado)
            return;

        if (camara != null)
        {
            camara.transform.position = posicionCamara;
            camara.orthographicSize = tamanoCamara;
        }
        encuadreGuardado = false;
    }

    private void PrepararPosesRosadas()
    {
        Texture2D hoja = Resources.Load<Texture2D>("JabonRosado");
        if (hoja == null)
            return;

        float ppu = (hoja.height / 3f) / 4.35f;
        for (int i = 0; i < posesRosadas.Length; i++)
        {
            int columna = i % 4, fila = 2 - i / 4;
            int izquierda = columna * hoja.width / 4, derecha = (columna + 1) * hoja.width / 4;
            int abajo = fila * hoja.height / 3, arriba = (fila + 1) * hoja.height / 3;
            posesRosadas[i] = Sprite.Create(hoja, new Rect(izquierda, abajo, derecha - izquierda, arriba - abajo),
                new Vector2(.5f, .5f), ppu, 0, SpriteMeshType.FullRect);
        }
    }

    private void MostrarPoseRosada(float t)
    {
        if (t < CapaCompleta)
            return;

        int pose;
        if (t < InicioMarcha)
            pose = t < 5.66f ? 0 : t < 5.95f ? 1 : t < 6.55f ? 2 : 3;
        else if (t < InicioPasoEntreBarrotes)
            pose = 4 + Mathf.FloorToInt((t - InicioMarcha) / .105f) % 4;
        else
            pose = t < 8.89f ? 8 : t < 9.23f ? 9 : t < 10.16f ? 10 : 11;
        if (posesRosadas[pose] != null)
            personaje.sprite = posesRosadas[pose];

        if (t >= InicioPasoEntreBarrotes)
        {
            float avance = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(8.56f, 9.28f, t));
            Vector3 recipienteEnSuelo = botella.position;
            Vector3 posicion = personaje.transform.position;
            posicion.x = Mathf.Lerp(finRastroX, contactoX + 1.15f, avance);
            posicion.y = .36f;
            personaje.transform.position = posicion;
            botella.position = recipienteEnSuelo;
        }
    }

    private void DibujarChorro(bool visible, Vector3 boca, Vector3 centro, float t)
    {
        if (chorro == null)
            return;
        chorro.enabled = visible;
        if (!visible)
            return;

        chorro.positionCount = 12;
        chorro.startColor = new Color(1f, .67f, .84f, 1f);
        chorro.endColor = new Color(.92f, .28f, .61f, .97f);
        chorro.startWidth = .095f + .018f * Mathf.Sin(t * 12f);
        chorro.endWidth = .19f;
        for (int i = 0; i < chorro.positionCount; i++)
        {
            float u = i / 11f;
            Vector3 p = Vector3.Lerp(boca, centro + new Vector3(-.15f, 1.05f), u);
            p.x += .075f * Mathf.Sin(u * 8f - t * 21f) * u;
            chorro.SetPosition(i, p);
        }
    }

    private void DibujarCapa(float t, Vector3 centro)
    {
        if (materialCapa == null || personaje.sprite == null || t < InicioVertido)
            return;

        if (personaje.sharedMaterial != materialCapa)
            personaje.sharedMaterial = materialCapa;

        float avance = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(9.04f, 9.46f, t));
        bool separado = t > 9.04f;
        Bounds limites = personaje.sprite.bounds;
        float corte = Mathf.Lerp(limites.min.y, limites.max.y, t < 10.16f ? .608f : .596f);
        float cobertura = t >= CapaCompleta && posesRosadas[0] != null ? 0f :
            Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(InicioVertido, CapaCompleta, t));
        cabezaProps.SetFloat(Capa, cobertura);
        cabezaProps.SetFloat(Corte, corte);
        cabezaProps.SetFloat(Parte, separado ? 1f : 0f);
        personaje.SetPropertyBlock(cabezaProps);
        cuerpo.enabled = separado;
        if (!separado)
        {
            if (cuello != null)
                cuello.enabled = false;
            return;
        }

        cuerpo.sprite = personaje.sprite;
        cuerpo.flipX = personaje.flipX;
        cuerpo.flipY = personaje.flipY;
        var deslizamiento = new Vector3(-avance * 2.23f, -avance * .12f);
        cuerpo.transform.position = centro + deslizamiento;
        cuerpoProps.SetFloat(Capa, cobertura);
        cuerpoProps.SetFloat(Corte, corte);
        cuerpoProps.SetFloat(Parte, -1f);
        cuerpo.SetPropertyBlock(cuerpoProps);

        if (cuello == null)
            return;
        Vector3 baseCabeza = personaje.transform.TransformPoint(new Vector3(-.43f, corte));
        cuello.enabled = true;
        cuello.positionCount = 3;
        cuello.startWidth = .09f;
        cuello.endWidth = .075f;
        cuello.startColor = cuello.endColor = new Color(.91f, .31f, .59f);
        cuello.SetPosition(0, baseCabeza + deslizamiento);
        cuello.SetPosition(1, baseCabeza + deslizamiento * .5f + Vector3.down * .10f);
        cuello.SetPosition(2, baseCabeza);
    }

    private void DibujarDestellos(float t, Vector3 centro)
    {
        if (destellos == null)
            return;

        bool idea = t >= 2.88f && t < 3.47f;
        bool golpe = t >= 9.29f && t < 9.48f;
        for (int i = 0; i < destellos.Length; i++)
        {
            LineRenderer linea = destellos[i];
            linea.enabled = idea || golpe;
            if (!linea.enabled)
                continue;

            float a = (i * 28f + 34f) * Mathf.Deg2Rad;
            Vector3 direccion = new Vector3(Mathf.Cos(a), Mathf.Sin(a));
            Vector3 origen = idea ? centro + new Vector3(0f, 1.77f) : new Vector3(contactoX, centro.y + 1.3f);
            linea.positionCount = 2;
            linea.startWidth = .043f;
            linea.endWidth = .018f;
            linea.startColor = linea.endColor = idea ? new Color(1f, .82f, .13f) : new Color(1f, .92f, .61f);
            linea.SetPosition(0, origen + direccion * .14f);
            linea.SetPosition(1, origen + direccion * (.33f + i % 2 * .07f));
        }
    }

    private LineRenderer CrearLinea(string nombre, int orden)
    {
        var objeto = new GameObject(nombre);
        objeto.transform.SetParent(transform, false);
        var linea = objeto.AddComponent<LineRenderer>();
        linea.sharedMaterial = material;
        linea.sortingOrder = orden;
        linea.numCapVertices = 3;
        linea.enabled = false;
        return linea;
    }

    private void CrearReja(int indice, Rect recorte)
    {
        Sprite baseSprite = fondo.sprite;
        rejas[indice] = Sprite.Create(baseSprite.texture, recorte, new Vector2(.5f, .5f), baseSprite.pixelsPerUnit);
        var objeto = new GameObject("Barrote frontal");
        objeto.transform.SetParent(transform, false);
        barrotes[indice] = objeto.transform;
        ColocarReja(objeto.transform, recorte.center);
        var renderer = objeto.AddComponent<SpriteRenderer>();
        renderer.sprite = rejas[indice];
        renderer.sharedMaterial = fondo.sharedMaterial;
        renderer.color = fondo.color;
        renderer.sortingOrder = 10;
    }

    private void ColocarReja(Transform barrote, Vector2 centroRecorte)
    {
        Sprite baseSprite = fondo.sprite;
        Vector2 origen = (centroRecorte - baseSprite.pivot) / baseSprite.pixelsPerUnit;
        barrote.position = fondo.transform.TransformPoint(origen);
        barrote.rotation = fondo.transform.rotation;
        Vector3 escala = fondo.transform.lossyScale;
        Vector3 padre = transform.lossyScale;
        barrote.localScale = new Vector3(escala.x / padre.x, escala.y / padre.y, 1);
    }

    private void OnDestroy()
    {
        foreach (Sprite pose in posesRosadas)
            Destroy(pose);
        Destroy(materialCapa);
        Destroy(material);
        foreach (Sprite reja in rejas)
            Destroy(reja);
    }
}
