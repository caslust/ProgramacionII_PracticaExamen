using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement; // NUEVO

public class Spawn : MonoBehaviour
{
    [Header("Scriptable Objects")]
    [SerializeField] Oleadas[] datosOleada;

    [Header("Control de Oleadas")]
    public int oleadaActual = 0;
    public int enemigosVivos;

    [Header("Enemigos de Dia")]
    [SerializeField] GameObject enemigo1;
    [SerializeField] GameObject enemigo2;
    [SerializeField] GameObject enemigo3;

    [Header("Enemigo de Noche")]
    [SerializeField] GameObject enemigoOleanaDeNoche;

    [SerializeField] Transform posicionEnemigo;

    [Header("Tiempo de Spawn")]
    [SerializeField] int cuantosEnemigosQuieresQueSalgan;
    [SerializeField] int comienzo;
    [SerializeField] int EsperaDeCadaIntaciamiento;

    [Header("Spawn Oleada Final")]
    [SerializeField] int CuantosEnemigosQuieres;
    [SerializeField] int segundosDeEsperaAntesDeLaOleada;

    // NUEVO: Escena de los creditos.
    [Header("Escena Final")]
    [SerializeField] string escenaCreditos = "Creditos";
    [SerializeField] float tiempoAntesDeCreditos = 3f;

    Transform[] spawnEnemigo;

    Vector3 minimo = new Vector3(-17.57f, 0f, -18.19f);
    Vector3 maximo = new Vector3(17.57f, 0f, 18.19f);

    public void Start()
    {
        spawnEnemigo = new Transform[CuantosEnemigosQuieres];
    }

    public IEnumerator spawnsNormal()
    {
        if (oleadaActual >= datosOleada.Length)
        {
            yield break;
        }

        cuantosEnemigosQuieresQueSalgan =
            datosOleada[oleadaActual].cuantosEnemigosahi;

        TipoEnemigo[] tipos =
            datosOleada[oleadaActual].tipoEnemigo;

        if (tipos == null || tipos.Length == 0)
        {
            Debug.LogWarning("No hay tipos de enemigos configurados");
            yield break;
        }

        enemigosVivos = cuantosEnemigosQuieresQueSalgan;

        comienzo = 0;

        while (comienzo < cuantosEnemigosQuieresQueSalgan)
        {
            comienzo++;

            Vector3 posicion = new Vector3(
                Random.Range(minimo.x, maximo.x),
                minimo.y,
                Random.Range(minimo.z, maximo.z)
            );

            int indiceAleatorio = Random.Range(0, tipos.Length);

            TipoEnemigo tipoSeleccionado = tipos[indiceAleatorio];

            switch (tipoSeleccionado)
            {
                case TipoEnemigo.enemigo1:

                    Instantiate(
                        enemigo1,
                        posicion,
                        posicionEnemigo.rotation
                    );

                    break;

                case TipoEnemigo.enemigo2:

                    Instantiate(
                        enemigo2,
                        posicion,
                        posicionEnemigo.rotation
                    );

                    break;

                case TipoEnemigo.enemigo3:

                    Instantiate(
                        enemigo3,
                        posicion,
                        posicionEnemigo.rotation
                    );

                    break;
            }

            if (comienzo < cuantosEnemigosQuieresQueSalgan)
            {
                yield return new WaitForSeconds(
                    EsperaDeCadaIntaciamiento
                );
            }
        }
    }

    public void MurioEnemigoDeDia()
    {
        if (enemigosVivos <= 0) return;

        enemigosVivos--;

        Debug.Log("Enemigos restantes: " + enemigosVivos);

        if (enemigosVivos == 0)
        {
            oleadaActual++;

            if (oleadaActual < datosOleada.Length)
            {
                Debug.Log("Comienza la oleada: " + (oleadaActual + 1));

                StartCoroutine(spawnsNormal());
            }
            else
            {
                Debug.Log("Completaste todas las oleadas");
            }
        }
    }

    public IEnumerator spawnsOrdaFinal()
    {
        yield return new WaitForSeconds(
            segundosDeEsperaAntesDeLaOleada
        );

        SistemaDiaNoche sistemaDiaNoche =
            FindAnyObjectByType<SistemaDiaNoche>();

        sistemaDiaNoche.enemigosVivosOleada = spawnEnemigo.Length;

        for (int i = 0; i < spawnEnemigo.Length; i++)
        {
            Vector3 posicionOleada = new Vector3(
                Random.Range(minimo.x, maximo.x),
                minimo.y,
                Random.Range(minimo.z, maximo.z)
            );

            spawnEnemigo[i] = Instantiate(
                enemigoOleanaDeNoche,
                posicionOleada,
                posicionEnemigo.rotation
            ).transform;
        }

        // NUEVO: Esperar hasta que mueran todos los enemigos nocturnos.
        yield return new WaitUntil(
            () => sistemaDiaNoche.enemigosVivosOleada <= 0
        );

        Debug.Log("Completaste la oleada nocturna");

        // NUEVO: Esperar antes de cargar los creditos.
        yield return new WaitForSecondsRealtime(tiempoAntesDeCreditos);

        // NUEVO: Cambiar de escena.
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaCreditos);
    }
}