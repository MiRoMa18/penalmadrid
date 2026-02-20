using UnityEngine;

/// <summary>
/// Genera el escenario completo del área de penalti al entrar en Play.
/// Adjunta este script a un GameObject vacío llamado "ScenarioBuilder" en la escena.
///
/// Coordenadas de referencia:
///   - Línea de gol    → Z = 0
///   - Frente del área → Z = AREA_LARGO  (16.5 m)
///   - Centro X        → X = 0
/// </summary>
public class ScenarioBuilder : MonoBehaviour
{
    // ══════════════════════════════════════════════════════════════════════
    //  DIMENSIONES FIFA (metros = unidades Unity)
    // ══════════════════════════════════════════════════════════════════════

    // Área grande (área del portero)
    private const float AREA_ANCHO        = 40.32f;
    private const float AREA_LARGO        = 16.5f;

    // Área pequeña (área de 6 metros)
    private const float AREA_PEQ_ANCHO    = 18.32f;
    private const float AREA_PEQ_LARGO    = 5.5f;

    // Penalti y semicírculo
    private const float PUNTO_PENALTI_Z   = 11f;
    private const float RADIO_SEMICIRCULO = 9.15f;

    // Portería
    private const float PORTERIA_ANCHO    = 7.32f;
    private const float PORTERIA_ALTO     = 2.44f;
    private const float GROSOR_POSTE      = 0.12f;
    private const float PROF_RED          = 2.2f;     // profundidad de la red hacia atrás

    // ══════════════════════════════════════════════════════════════════════
    //  MATERIALES
    // ══════════════════════════════════════════════════════════════════════

    private Material matCespedClaro;
    private Material matCespedOscuro;
    private Material matLineas;
    private Material matPorteria;
    private Material matRed;
    private Material matValla;
    private Material matVallaBanda;
    private Material matTribuna;
    private Material matAsiento;
    private Material matFoco;

    // ══════════════════════════════════════════════════════════════════════
    //  ENTRADA — orden de construcción
    // ══════════════════════════════════════════════════════════════════════

    void Awake()
    {
        CrearMateriales();
        CrearSuelo();
        CrearLineas();
        CrearPorteria();
        CrearRed();
        CrearVallas();
        CrearTribunas();
        CrearFocos();
        DesactivarPlaneOriginal();
        CrearColisionesPorteria();
        CrearColisionesVallas();
    }

    // ══════════════════════════════════════════════════════════════════════
    //  MATERIALES
    // ══════════════════════════════════════════════════════════════════════

    void CrearMateriales()
    {
        matCespedClaro  = MatStandard(new Color(0.18f, 0.58f, 0.16f), 0f,    0f);
        matCespedOscuro = MatStandard(new Color(0.12f, 0.45f, 0.10f), 0f,    0f);
        matLineas       = MatStandard(new Color(0.95f, 0.95f, 0.92f), 0f,    0f);
        matPorteria     = MatStandard(Color.white,                     0.65f, 0.15f);
        matRed          = MatStandard(new Color(0.9f,  0.9f,  0.9f),  0f,    0f);
        matValla        = MatStandard(new Color(0.85f, 0.85f, 0.85f), 0.3f,  0.05f);
        matVallaBanda   = MatStandard(new Color(0.05f, 0.35f, 0.75f), 0f,    0f);
        matTribuna      = MatStandard(new Color(0.22f, 0.22f, 0.25f), 0f,    0f);
        matAsiento      = MatStandard(new Color(0.65f, 0.08f, 0.08f), 0f,    0f);

        matFoco = new Material(Shader.Find("Standard"));
        matFoco.color = new Color(1f, 1f, 0.85f);
        matFoco.EnableKeyword("_EMISSION");
        matFoco.SetColor("_EmissionColor", new Color(1f, 0.98f, 0.75f) * 3f);
    }

    // ══════════════════════════════════════════════════════════════════════
    //  SUELO — franjas de césped alternadas (efecto cortacésped)
    // ══════════════════════════════════════════════════════════════════════

    void CrearSuelo()
    {
        const float MARGEN       = 14f;   // margen exterior visible más allá del área
        const float ANCHO_FRANJA = 5f;
        const float Y_BASE       = -0.05f;
        const float GROSOR       = 0.1f;

        float totalAncho = AREA_ANCHO + MARGEN * 2f;
        float totalLargo = AREA_LARGO + MARGEN * 2f;
        float zCentro    = AREA_LARGO / 2f;

        // — Capa base continua (césped oscuro) con collider para que el jugador no caiga
        GameObject sueloBase = GameObject.CreatePrimitive(PrimitiveType.Cube);
        sueloBase.name = "SueloBase";
        sueloBase.tag  = "Suelo";
        sueloBase.transform.position   = new Vector3(0, Y_BASE, zCentro);
        sueloBase.transform.localScale = new Vector3(totalAncho, GROSOR, totalLargo);
        sueloBase.GetComponent<Renderer>().material = matCespedOscuro;
        // BoxCollider se conserva intencionadamente

        // — Franjas claras encima (cada dos franjas, una es clara)
        float zInicio = -MARGEN;
        float zFin    = AREA_LARGO + MARGEN;
        int   indice  = 0;

        for (float z = zInicio; z < zFin; z += ANCHO_FRANJA)
        {
            if (indice % 2 == 0)
            {
                float largo = Mathf.Min(ANCHO_FRANJA, zFin - z);
                Cubo("Franja_" + indice, matCespedClaro,
                    new Vector3(0, Y_BASE + 0.001f, z + largo * 0.5f),
                    new Vector3(totalAncho, GROSOR, largo),
                    padre: null);
            }
            indice++;
        }
    }

    // ══════════════════════════════════════════════════════════════════════
    //  LÍNEAS DEL CAMPO
    // ══════════════════════════════════════════════════════════════════════

    void CrearLineas()
    {
        const float G = 0.10f;    // grosor de línea (metros)
        const float Y = 0.002f;   // altura sobre el suelo

        float hA = AREA_ANCHO     / 2f;
        float hP = AREA_PEQ_ANCHO / 2f;

        // — Línea de gol
        Linea("LineaGol",
            new Vector3(0, Y, 0),
            new Vector3(AREA_ANCHO + G, G, G));

        // — Área grande
        Linea("AreaGrande_IZQ",
            new Vector3(-hA, Y, AREA_LARGO * 0.5f),
            new Vector3(G, G, AREA_LARGO));
        Linea("AreaGrande_DER",
            new Vector3( hA, Y, AREA_LARGO * 0.5f),
            new Vector3(G, G, AREA_LARGO));
        Linea("AreaGrande_Frente",
            new Vector3(0, Y, AREA_LARGO),
            new Vector3(AREA_ANCHO + G, G, G));

        // — Área pequeña
        Linea("AreaPeq_IZQ",
            new Vector3(-hP, Y, AREA_PEQ_LARGO * 0.5f),
            new Vector3(G, G, AREA_PEQ_LARGO));
        Linea("AreaPeq_DER",
            new Vector3( hP, Y, AREA_PEQ_LARGO * 0.5f),
            new Vector3(G, G, AREA_PEQ_LARGO));
        Linea("AreaPeq_Frente",
            new Vector3(0, Y, AREA_PEQ_LARGO),
            new Vector3(AREA_PEQ_ANCHO + G, G, G));

        // — Punto de penalti
        GameObject punto = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        punto.name = "PuntoPenalti";
        punto.transform.position   = new Vector3(0, Y, PUNTO_PENALTI_Z);
        punto.transform.localScale = new Vector3(0.22f, 0.008f, 0.22f);
        punto.GetComponent<Renderer>().material = matLineas;
        Destroy(punto.GetComponent<CapsuleCollider>());

        // — Semicírculo exterior (sólo la parte que sobresale del área grande)
        CrearSemicirculo(
            centro:    new Vector3(0, Y, PUNTO_PENALTI_Z),
            radio:     RADIO_SEMICIRCULO,
            zCorte:    AREA_LARGO,
            grosor:    G);
    }

    /// <summary>Dibuja el semicírculo como segmentos de cubo, sólo los arcos que quedan
    /// más allá de <paramref name="zCorte"/> (frente del área grande).</summary>
    void CrearSemicirculo(Vector3 centro, float radio, float zCorte, float grosor)
    {
        const int  SEGMENTOS = 64;
        const float ALTO     = 0.012f;

        GameObject padre = new GameObject("Semicirculo");

        for (int i = 0; i < SEGMENTOS; i++)
        {
            float a1 = Mathf.PI * i       / SEGMENTOS;
            float a2 = Mathf.PI * (i + 1) / SEGMENTOS;

            Vector3 p1 = new Vector3(
                centro.x + radio * Mathf.Sin(a1),
                centro.y,
                centro.z + radio * Mathf.Cos(a1));
            Vector3 p2 = new Vector3(
                centro.x + radio * Mathf.Sin(a2),
                centro.y,
                centro.z + radio * Mathf.Cos(a2));

            // Descartar los segmentos dentro del área grande
            float zMedio = (p1.z + p2.z) * 0.5f;
            if (zMedio < zCorte) continue;

            float     len = Vector3.Distance(p1, p2) + 0.005f;
            Vector3   mid = (p1 + p2) * 0.5f;
            Vector3   dir = (p2 - p1).normalized;

            GameObject seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
            seg.name = "SemicirculoSeg_" + i;
            seg.transform.SetParent(padre.transform);
            seg.transform.position   = mid;
            seg.transform.localScale = new Vector3(grosor, ALTO, len);
            seg.transform.rotation   = Quaternion.LookRotation(dir);
            seg.GetComponent<Renderer>().material = matLineas;
            Destroy(seg.GetComponent<BoxCollider>());
        }
    }

    // ══════════════════════════════════════════════════════════════════════
    //  PORTERÍA — postes cilíndricos con marco completo
    // ══════════════════════════════════════════════════════════════════════

    void CrearPorteria()
    {
        GameObject porteria = new GameObject("Porteria");
        float hA = PORTERIA_ANCHO / 2f;

        // Postes frontales verticales
        PosteVertical(porteria, "PosteIZQ",     new Vector3(-hA, 0,  0));
        PosteVertical(porteria, "PosteDER",     new Vector3( hA, 0,  0));

        // Travesaño frontal
        Travesano(porteria, "Travesano",
            new Vector3(-hA, PORTERIA_ALTO, 0),
            new Vector3( hA, PORTERIA_ALTO, 0));

        // Postes traseros verticales
        PosteVertical(porteria, "PosteTrasIZQ", new Vector3(-hA, 0, -PROF_RED));
        PosteVertical(porteria, "PosteTrasDER", new Vector3( hA, 0, -PROF_RED));

        // Barra superior trasera
        Travesano(porteria, "BarraTrasera",
            new Vector3(-hA, PORTERIA_ALTO, -PROF_RED),
            new Vector3( hA, PORTERIA_ALTO, -PROF_RED));

        // Barras diagonales superiores (travesaño → barra trasera)
        Travesano(porteria, "DiagonalSup_IZQ",
            new Vector3(-hA, PORTERIA_ALTO,          0),
            new Vector3(-hA, PORTERIA_ALTO, -PROF_RED));
        Travesano(porteria, "DiagonalSup_DER",
            new Vector3( hA, PORTERIA_ALTO,          0),
            new Vector3( hA, PORTERIA_ALTO, -PROF_RED));

        // Barras inferiores laterales (suelo frontal → suelo trasero)
        Travesano(porteria, "DiagonalInf_IZQ",
            new Vector3(-hA, GROSOR_POSTE * 0.5f,          0),
            new Vector3(-hA, GROSOR_POSTE * 0.5f, -PROF_RED));
        Travesano(porteria, "DiagonalInf_DER",
            new Vector3( hA, GROSOR_POSTE * 0.5f,          0),
            new Vector3( hA, GROSOR_POSTE * 0.5f, -PROF_RED));
    }

    void PosteVertical(GameObject padre, string nombre, Vector3 posBase)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        obj.name = nombre;
        obj.transform.SetParent(padre.transform);
        obj.transform.position   = posBase + new Vector3(0, PORTERIA_ALTO * 0.5f, 0);
        obj.transform.localScale = new Vector3(GROSOR_POSTE, PORTERIA_ALTO * 0.5f, GROSOR_POSTE);
        obj.GetComponent<Renderer>().material = matPorteria;
        // CapsuleCollider se conserva para detección de disparos
    }

    void Travesano(GameObject padre, string nombre, Vector3 desde, Vector3 hasta)
    {
        float   len = Vector3.Distance(desde, hasta);
        Vector3 mid = (desde + hasta) * 0.5f;
        Vector3 dir = (hasta - desde).normalized;

        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        obj.name = nombre;
        obj.transform.SetParent(padre.transform);
        obj.transform.position   = mid;
        obj.transform.localScale = new Vector3(GROSOR_POSTE, len * 0.5f, GROSOR_POSTE);
        obj.transform.rotation   = Quaternion.FromToRotation(Vector3.up, dir);
        obj.GetComponent<Renderer>().material = matPorteria;
        Destroy(obj.GetComponent<CapsuleCollider>());
    }

    // ══════════════════════════════════════════════════════════════════════
    //  RED — malla de hilos horizontales y verticales
    // ══════════════════════════════════════════════════════════════════════

    void CrearRed()
    {
        GameObject red = new GameObject("Red");
        float hA       = PORTERIA_ANCHO / 2f;
        float grosor   = 0.025f;
        int   divH     = 12;   // columnas
        int   divV     = 8;    // filas

        // — Panel fondo (plano XY al fondo de la portería)
        for (int fila = 0; fila <= divV; fila++)
        {
            float y = PORTERIA_ALTO * fila / divV;
            Hilo(red, "Fondo_H_" + fila,
                new Vector3(-hA, y, -PROF_RED),
                new Vector3( hA, y, -PROF_RED), grosor);
        }
        for (int col = 0; col <= divH; col++)
        {
            float x = Mathf.Lerp(-hA, hA, (float)col / divH);
            Hilo(red, "Fondo_V_" + col,
                new Vector3(x, 0,             -PROF_RED),
                new Vector3(x, PORTERIA_ALTO, -PROF_RED), grosor);
        }

        // — Panel techo
        int divTecho = 5;
        for (int fila = 0; fila <= divTecho; fila++)
        {
            float z = Mathf.Lerp(0, -PROF_RED, (float)fila / divTecho);
            Hilo(red, "Techo_H_" + fila,
                new Vector3(-hA, PORTERIA_ALTO, z),
                new Vector3( hA, PORTERIA_ALTO, z), grosor);
        }
        for (int col = 0; col <= divH; col++)
        {
            float x = Mathf.Lerp(-hA, hA, (float)col / divH);
            Hilo(red, "Techo_V_" + col,
                new Vector3(x, PORTERIA_ALTO,      0),
                new Vector3(x, PORTERIA_ALTO, -PROF_RED), grosor);
        }

        // — Paneles laterales
        CrearPanelLateral(red, "Lat_IZQ", -hA, divV, divTecho, grosor);
        CrearPanelLateral(red, "Lat_DER",  hA, divV, divTecho, grosor);
    }

    void CrearPanelLateral(GameObject padre, string prefijo, float x, int divV, int divZ, float grosor)
    {
        // Hilos de profundidad (eje Z)
        for (int fila = 0; fila <= divV; fila++)
        {
            float y = PORTERIA_ALTO * fila / divV;
            Hilo(padre, prefijo + "_H_" + fila,
                new Vector3(x, y,          0),
                new Vector3(x, y, -PROF_RED), grosor);
        }
        // Hilos verticales (eje Y)
        for (int col = 0; col <= divZ; col++)
        {
            float z = Mathf.Lerp(0, -PROF_RED, (float)col / divZ);
            Hilo(padre, prefijo + "_V_" + col,
                new Vector3(x, 0,             z),
                new Vector3(x, PORTERIA_ALTO, z), grosor);
        }
    }

    void Hilo(GameObject padre, string nombre, Vector3 desde, Vector3 hasta, float grosor)
    {
        float len = Vector3.Distance(desde, hasta);
        if (len < 0.001f) return;

        Vector3 mid = (desde + hasta) * 0.5f;
        Vector3 dir = (hasta - desde).normalized;

        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        obj.name = nombre;
        obj.transform.SetParent(padre.transform);
        obj.transform.position   = mid;
        obj.transform.localScale = new Vector3(grosor, len * 0.5f, grosor);
        obj.transform.rotation   = Quaternion.FromToRotation(Vector3.up, dir);
        obj.GetComponent<Renderer>().material = matRed;
        Destroy(obj.GetComponent<CapsuleCollider>());
    }

    // ══════════════════════════════════════════════════════════════════════
    //  VALLAS PERIMETRALES + BANDAS PUBLICITARIAS
    // ══════════════════════════════════════════════════════════════════════

    void CrearVallas()
    {
        float hA     = AREA_ANCHO / 2f;
        float alto   = 1.0f;
        float grosor = 0.2f;
        float offset = 3.0f;   // separación de la línea del área

        // Valla frontal (frente del área)
        CrearValla("VallaFrontal",
            new Vector3(0, alto * 0.5f, AREA_LARGO + offset),
            new Vector3(AREA_ANCHO + offset * 2f, alto, grosor));

        // Valla lateral izquierda
        CrearValla("VallaLat_IZQ",
            new Vector3(-hA - offset, alto * 0.5f, AREA_LARGO * 0.5f),
            new Vector3(grosor, alto, AREA_LARGO + offset * 2f));

        // Valla lateral derecha
        CrearValla("VallaLat_DER",
            new Vector3( hA + offset, alto * 0.5f, AREA_LARGO * 0.5f),
            new Vector3(grosor, alto, AREA_LARGO + offset * 2f));

        // Valla trasera (detrás de la portería)
        CrearValla("VallaTrasera",
            new Vector3(0, alto * 0.5f, -offset),
            new Vector3(AREA_ANCHO + offset * 2f, alto, grosor));    

        // Postes de esquina en las 4 esquinas del área grande
        CrearPosteEsquina(new Vector3(-hA, 0, 0));
        CrearPosteEsquina(new Vector3( hA, 0, 0));
        CrearPosteEsquina(new Vector3(-hA, 0, AREA_LARGO));
        CrearPosteEsquina(new Vector3( hA, 0, AREA_LARGO));
    }

    void CrearValla(string nombre, Vector3 pos, Vector3 escala)
    {
        GameObject padre = new GameObject(nombre);

        // Banda publicitaria (parte inferior, azul)
        GameObject banda = GameObject.CreatePrimitive(PrimitiveType.Cube);
        banda.name = nombre + "_Banda";
        banda.transform.SetParent(padre.transform);
        banda.transform.position   = new Vector3(pos.x, pos.y * 0.5f, pos.z);
        banda.transform.localScale = new Vector3(escala.x, escala.y * 0.8f, escala.z);
        banda.GetComponent<Renderer>().material = matVallaBanda;
        // BoxCollider conservado

        // Perfil metálico superior (sin collider)
        Cubo(nombre + "_Perfil", matValla,
            new Vector3(pos.x, pos.y + escala.y * 0.45f, pos.z),
            new Vector3(escala.x, escala.y * 0.15f, escala.z),
            padre);
    }

    void CrearPosteEsquina(Vector3 posBase)
    {
        GameObject poste = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        poste.name = "PosteEsquina";
        poste.transform.position   = posBase + new Vector3(0, 0.8f, 0);
        poste.transform.localScale = new Vector3(0.08f, 0.8f, 0.08f);
        poste.GetComponent<Renderer>().material =
            MatStandard(new Color(0.9f, 0.8f, 0.05f), 0.3f, 0f);
        Destroy(poste.GetComponent<CapsuleCollider>());
    }

    // ══════════════════════════════════════════════════════════════════════
    //  TRIBUNAS ESCALONADAS
    // ══════════════════════════════════════════════════════════════════════

    void CrearTribunas()
    {
        float hA       = AREA_ANCHO / 2f;
        int   nGradas  = 5;
        float altGrada = 1.4f;
        float profGrad = 2.2f;
        float sep      = 6.0f;   // separación respecto a las vallas

        // Tribuna lateral izquierda
        CrearTribunaEscalonada("Tribuna_IZQ",
            origen:       new Vector3(-hA - sep, 0, AREA_LARGO * 0.5f),
            dirExpansion: new Vector3(-1, 0, 0),
            largo:        new Vector3(0, 0, AREA_LARGO + 14f),
            nGradas, altGrada, profGrad);

        // Tribuna lateral derecha
        CrearTribunaEscalonada("Tribuna_DER",
            origen:       new Vector3( hA + sep, 0, AREA_LARGO * 0.5f),
            dirExpansion: new Vector3(1, 0, 0),
            largo:        new Vector3(0, 0, AREA_LARGO + 14f),
            nGradas, altGrada, profGrad);

        // Tribuna frontal
        CrearTribunaEscalonada("Tribuna_Frontal",
            origen:       new Vector3(0, 0, AREA_LARGO + sep),
            dirExpansion: new Vector3(0, 0, 1),
            largo:        new Vector3(AREA_ANCHO + 20f, 0, 1f),
            nGradas, altGrada, profGrad);

        // Tribuna trasera (detrás de la portería)
        CrearTribunaEscalonada("Tribuna_Trasera",
            origen:       new Vector3(0, 0, -sep),
            dirExpansion: new Vector3(0, 0, -1),
            largo:        new Vector3(AREA_ANCHO + 20f, 0, 1f),
            nGradas, altGrada, profGrad);
    }

    void CrearTribunaEscalonada(string nombre, Vector3 origen, Vector3 dirExpansion,
        Vector3 largo, int nGradas, float altGrada, float profGrada)
    {
        GameObject padre = new GameObject(nombre);

        for (int i = 0; i < nGradas; i++)
        {
            float altCentro  = (i + 0.5f) * altGrada;
            float profOffset = (i + 0.5f) * profGrada;
            Vector3 pos = origen + dirExpansion * profOffset;
            pos.y = altCentro * 0.5f;

            // Forma del escalón según el eje de expansión
            Vector3 escala = Mathf.Abs(dirExpansion.x) > 0.5f
                ? new Vector3(profGrada, altCentro, Mathf.Abs(largo.z))
                : new Vector3(Mathf.Abs(largo.x), altCentro, profGrada);

            Cubo(nombre + "_Grada_"   + i, matTribuna, pos, escala, padre);

            // Asientos en el borde interior del escalón
            Vector3 posAsiento = pos;
            posAsiento.y = altCentro + 0.15f;
            Vector3 escAsiento = escala;
            escAsiento.y = 0.3f;

            if (Mathf.Abs(dirExpansion.x) > 0.5f)
                posAsiento.x = pos.x - dirExpansion.x * profGrada * 0.35f;
            else
                posAsiento.z = pos.z - dirExpansion.z * profGrada * 0.35f;

            Cubo(nombre + "_Asiento_" + i, matAsiento, posAsiento, escAsiento, padre);
        }
    }

    // ══════════════════════════════════════════════════════════════════════
    //  FOCOS DE ESTADIO — 4 torres con spotlights
    // ══════════════════════════════════════════════════════════════════════

    void CrearFocos()
    {
        // Reducir luz ambiental para simular ambiente de estadio nocturno
        Light luzDireccional = FindObjectOfType<Light>();
        if (luzDireccional != null && luzDireccional.type == LightType.Directional)
        {
            luzDireccional.intensity = 0.4f;
            luzDireccional.color = new Color(0.6f, 0.65f, 0.75f);
        }
        RenderSettings.ambientLight = new Color(0.2f, 0.22f, 0.28f);

        float hA          = AREA_ANCHO / 2f;
        float alturaTorre = 22f;
        float offsetX     = hA + 8f;
        float offsetZ     = 4f;
        float zCentro     = AREA_LARGO * 0.5f;

        // Posiciones de las 4 torres (en pares izquierda/derecha)
        Vector3[] posiciones = {
            new Vector3(-offsetX, alturaTorre, zCentro - offsetZ),
            new Vector3( offsetX, alturaTorre, zCentro - offsetZ),
            new Vector3(-offsetX, alturaTorre, zCentro + offsetZ),
            new Vector3( offsetX, alturaTorre, zCentro + offsetZ),
        };

        for (int i = 0; i < posiciones.Length; i++)
        {
            Vector3 top = posiciones[i];

            // — Mástil cilíndrico
            GameObject torre = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            torre.name = "Torre_" + i;
            torre.transform.position   = new Vector3(top.x, alturaTorre * 0.5f, top.z);
            torre.transform.localScale = new Vector3(0.5f, alturaTorre * 0.5f, 0.5f);
            torre.GetComponent<Renderer>().material = matTribuna;
            Destroy(torre.GetComponent<CapsuleCollider>());

            // — Brazo horizontal
            Cubo("Brazo_" + i, matTribuna,
                new Vector3(top.x, top.y + 0.3f, top.z),
                new Vector3(2.5f, 0.2f, 0.2f),
                padre: null);

            // — Cuerpo del foco (mesh emisivo)
            Cubo("FocoMesh_" + i, matFoco,
                new Vector3(top.x, top.y, top.z),
                new Vector3(1.8f, 0.35f, 0.5f),
                padre: null);

            // — Spotlight
            GameObject focoGO = new GameObject("FocoLuz_" + i);
            focoGO.transform.position = top + new Vector3(0, -0.5f, 0);
            Light spot     = focoGO.AddComponent<Light>();
            spot.type      = LightType.Spot;
            spot.color     = new Color(1f, 0.97f, 0.88f);
            spot.intensity = 2f;
            spot.range     = 60f;
            spot.spotAngle = 55f;
            spot.shadows   = LightShadows.Soft;
            focoGO.transform.LookAt(new Vector3(0, 0.5f, zCentro));
        }
    }

    // ══════════════════════════════════════════════════════════════════════
    //  HELPERS
    // ══════════════════════════════════════════════════════════════════════

    /// <summary>Crea un cubo sin BoxCollider como hijo opcional de <paramref name="padre"/>.</summary>
    GameObject Cubo(string nombre, Material mat, Vector3 pos, Vector3 escala, GameObject padre)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = nombre;
        go.transform.position   = pos;
        go.transform.localScale = escala;
        go.GetComponent<Renderer>().material = mat;
        Destroy(go.GetComponent<BoxCollider>());
        if (padre != null) go.transform.SetParent(padre.transform);
        return go;
    }

    /// <summary>Crea una línea plana (cubo fino) sin BoxCollider.</summary>
    void Linea(string nombre, Vector3 pos, Vector3 escala)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = nombre;
        go.transform.position   = pos;
        go.transform.localScale = escala;
        go.GetComponent<Renderer>().material = matLineas;
        Destroy(go.GetComponent<BoxCollider>());
    }

    /// <summary>Crea un Material Standard con los parámetros dados.</summary>
    Material MatStandard(Color color, float gloss, float metal)
    {
        var m = new Material(Shader.Find("Standard"));
        m.color = color;
        m.SetFloat("_Glossiness", gloss);
        m.SetFloat("_Metallic",   metal);
        return m;
    }

    /// <summary>Desactiva el Plane por defecto de la escena si existe.</summary>
    void DesactivarPlaneOriginal()
    {
        GameObject plane = GameObject.Find("Plane");
        if (plane != null) plane.SetActive(false);
    }
    void CrearColisionesPorteria()
{
    float hA = PORTERIA_ANCHO / 2f;

    // Fondo de la red
    CuboCollider("ColRed_Fondo",
        new Vector3(0, PORTERIA_ALTO * 0.5f, -PROF_RED),
        new Vector3(PORTERIA_ANCHO, PORTERIA_ALTO, 0.1f));

    // Lateral izquierdo
    CuboCollider("ColRed_IZQ",
        new Vector3(-hA, PORTERIA_ALTO * 0.5f, -PROF_RED * 0.5f),
        new Vector3(0.1f, PORTERIA_ALTO, PROF_RED));

    // Lateral derecho
    CuboCollider("ColRed_DER",
        new Vector3(hA, PORTERIA_ALTO * 0.5f, -PROF_RED * 0.5f),
        new Vector3(0.1f, PORTERIA_ALTO, PROF_RED));

    // Techo
    CuboCollider("ColRed_Techo",
        new Vector3(0, PORTERIA_ALTO, -PROF_RED * 0.5f),
        new Vector3(PORTERIA_ANCHO, 0.1f, PROF_RED));
}

void CuboCollider(string nombre, Vector3 pos, Vector3 escala)
{
    GameObject go = new GameObject(nombre);
    go.transform.position = pos;
    go.transform.localScale = escala;
    go.AddComponent<BoxCollider>();
}
void CrearColisionesVallas()
{
    float hA = AREA_ANCHO / 2f;
    float offset = 3.0f;
    float alto = 5f; // altura del collider mayor que la valla para no poder saltar

    // Frontal
    CuboCollider("ColValla_Frontal",
        new Vector3(0, alto * 0.5f, AREA_LARGO + offset),
        new Vector3(AREA_ANCHO + offset * 2f, alto, 0.2f));

    // Trasera
    CuboCollider("ColValla_Trasera",
        new Vector3(0, alto * 0.5f, -offset),
        new Vector3(AREA_ANCHO + offset * 2f, alto, 0.2f));

    // Lateral izquierda
    CuboCollider("ColValla_IZQ",
        new Vector3(-hA - offset, alto * 0.5f, AREA_LARGO * 0.5f),
        new Vector3(0.2f, alto, AREA_LARGO + offset * 2f));

    // Lateral derecha
    CuboCollider("ColValla_DER",
        new Vector3(hA + offset, alto * 0.5f, AREA_LARGO * 0.5f),
        new Vector3(0.2f, alto, AREA_LARGO + offset * 2f));
}
}