using UnityEngine;
using UnityEngine.AI;

public class Enemigo : MonoBehaviour, IDanables
{
    [Header("Scriptable Object")]
    [SerializeField] Enemigos enemigo;

    [Header("Recurso")]
    public GameObject Recurso;

    [Range(0, 100)]
    public int porcentajeDeRecurso = 50;

    [Header("Dato De Enemigo")]
    public float vidaEnemigo;
    public float dano;

    [SerializeField] bool quienEsEnemigoNoche;

    private bool muerto;
    public Movimiento Player;

    //-----Maquina De Estados------

    public StateMachine stateMachine;
    public IdleState idleState;
    public ChaseState chaseState;
    public AttackState attackState;

    [Header("Variables Caminar")]
    public NavMeshAgent agente;
    public float RangoDeMovimientoRndom = 5;

    [Header("Variables Seguimiento")]
    public float RadioDeDeteccion;
    public LayerMask playerMask;

    [Header("Variables Ataque")]
    public float RadioDeAttaque;

    [Header("Variables Embestida")]
    public float RadioDeEmbestida;

    private void Awake()
    {
        stateMachine = new StateMachine();

        idleState = new IdleState(this, stateMachine);
        chaseState = new ChaseState(this, stateMachine);
        attackState = new AttackState(this, stateMachine);

        stateMachine.Inicializacion(idleState);
    }

    void Start()
    {
        Player = GameObject.Find("Player")
            .GetComponent<Movimiento>();

        // Cargar datos del ScriptableObject.
        if (enemigo != null)
        {
            vidaEnemigo = enemigo.Vida;
            dano = enemigo.daño;
            agente.speed = enemigo.velocidad;
        }
    }

    private void Update()
    {
        stateMachine.EstadoActual.FrameUpdate();

        // Persecucion.
        if (stateMachine.EstadoActual != chaseState &&
            Physics.CheckSphere(transform.position,
            RadioDeDeteccion, playerMask))
        {
            stateMachine.CambioDeEstado(chaseState);
        }
        else if (stateMachine.EstadoActual == chaseState &&
                 !Physics.CheckSphere(transform.position,
                 RadioDeDeteccion, playerMask))
        {
            stateMachine.CambioDeEstado(idleState);
        }

        // Ataque al jugador.
        if (stateMachine.EstadoActual != attackState &&
            Physics.CheckSphere(transform.position,
            RadioDeAttaque, playerMask))
        {
            stateMachine.CambioDeEstado(attackState);
        }
    }

    public void daño()
    {
        if (muerto) return;

        vidaEnemigo -= dano;

        Debug.Log($"tiene de vida {vidaEnemigo}");

        if (vidaEnemigo <= 0)
        {
            muerto = true;

            int numero = Random.Range(0, 100);

            if (numero < porcentajeDeRecurso && Recurso != null)
            {
                Instantiate(
                    Recurso,
                    transform.position,
                    Quaternion.identity
                );
            }

            // Enemigo nocturno.
            if (quienEsEnemigoNoche)
            {
                FindAnyObjectByType<SistemaDiaNoche>()
                    .MurioEnemigoDeNoche();
            }

            // NUEVO: Enemigo diurno.
            else
            {
                FindAnyObjectByType<Spawn>() .MurioEnemigoDeDia();
            }

            Destroy(gameObject);
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Radio de deteccion.
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position,
            RadioDeDeteccion
        );

        // Radio de ataque.
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            transform.position,
            RadioDeAttaque
        );
    }
}