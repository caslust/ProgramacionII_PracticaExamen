using UnityEngine;

public class ChaseState:EnemyState
{
    private Vector3 ultimaPosicionJugador;
    public ChaseState(Enemigo _enemigo, StateMachine _stateMachine) : base(_enemigo, _stateMachine)
    {
    }

    public override void EstadoEntrada()
    {
        ultimaPosicionJugador = enemigo.Player.transform.position;
    }
    public override void EstadoSalida()
    {
        base.EstadoSalida();
    }
    public override void FrameUpdate()
    {
        Vector3 direccion = enemigo.Player.transform.position - enemigo.transform.position;

        if (Physics.Raycast(enemigo.transform.position, direccion.normalized, out RaycastHit hit, enemigo.RadioDeDeteccion))
        {
            if (hit.transform.CompareTag("Player"))
            {
                ultimaPosicionJugador = hit.transform.position;
            }
        }

        enemigo.agente.SetDestination(ultimaPosicionJugador);

        if (Physics.CheckSphere(enemigo.transform.position,
    enemigo.RadioDeEmbestida, enemigo.playerMask))
        {
            stateMachine.CambioDeEstado(enemigo.attackState);
        }
    }
}
