using UnityEngine;

public class AttackState : EnemyState
{
    float temporisadorDeAttaques;
    float tiempoEntreAttaque = 2f;

    float timeBeForExit = 3.0f;
    float exitTimer;

    // Velocidad y aceleración
    float velocidadNormal;
    float aceleracionNormal;

    float velocidadAtaque = 200f;
    float aceleracionAtaque = 200f;

    public AttackState(Enemigo _enemigo, StateMachine _stateMachine) : base(_enemigo, _stateMachine)
    {
    }

    public override void EstadoEntrada()
    {
        base.EstadoEntrada();

        velocidadNormal = enemigo.agente.speed;
        aceleracionNormal = enemigo.agente.acceleration;

        enemigo.agente.speed = velocidadAtaque;
        enemigo.agente.acceleration = aceleracionAtaque;

        enemigo.agente.isStopped = true;
    }

    public override void EstadoSalida()
    {
        base.EstadoSalida();

        enemigo.agente.speed = velocidadNormal;
        enemigo.agente.acceleration = aceleracionNormal;

        enemigo.agente.isStopped = false;
    }

    public override void FrameUpdate()
    {
        base.FrameUpdate();
        if (Physics.CheckSphere(enemigo.transform.position, enemigo.RadioDeEmbestida, enemigo.playerMask))
        {
            enemigo.agente.speed = velocidadAtaque;
            enemigo.agente.acceleration = aceleracionAtaque;

            enemigo.agente.isStopped = false;
            enemigo.agente.SetDestination(enemigo.Player.transform.position);
        }

        enemigo.agente.SetDestination(enemigo.transform.position);

        if (temporisadorDeAttaques > tiempoEntreAttaque)
        {
            temporisadorDeAttaques = 0;

            Vector3 direction = enemigo.Player.transform.position - enemigo.transform.position;

            Ray attackRay = new Ray(enemigo.transform.position, direction);

            if (Physics.Raycast(attackRay))
            {
                Debug.Log("Le pego al jugador");
            }
        }

        temporisadorDeAttaques += Time.deltaTime;

        if (Vector3.Distance(enemigo.transform.position, enemigo.Player.transform.position) > enemigo.RadioDeAttaque)
        {
            exitTimer += Time.deltaTime;

            if (exitTimer > timeBeForExit)
            {
                enemigo.stateMachine.CambioDeEstado(enemigo.chaseState);
            }
        }
        else
        {
            exitTimer = 0;
        }
    }
}