using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class IdleState : EnemyState
{
    Vector3 PosicionObjetivo;

    private bool esperando = false;
    private Coroutine corrutinaEspera;

    public IdleState(Enemigo _enemigo, StateMachine _stateMachine)
        : base(_enemigo, _stateMachine)
    {
    }

    public override void EstadoEntrada()
    {
        base.EstadoEntrada();

        esperando = false;
        GetRandomPosition();
        enemigo.agente.SetDestination(PosicionObjetivo);
    }

    public override void EstadoSalida()
    {
        base.EstadoSalida();

        if (corrutinaEspera != null)
        {
            enemigo.StopCoroutine(corrutinaEspera);
            corrutinaEspera = null;
        }

        esperando = false;
    }

    public override void FrameUpdate()
    {
        if ((enemigo.transform.position - PosicionObjetivo).magnitude < 1.1f && !esperando)
        {
            esperando = true;
            corrutinaEspera = enemigo.StartCoroutine(EsperarParaMoverse());
        }
    }

    IEnumerator EsperarParaMoverse()
    {
        yield return new WaitForSeconds(3f);

        GetRandomPosition();
        enemigo.agente.SetDestination(PosicionObjetivo);

        esperando = false;
        corrutinaEspera = null;
    }

    public void GetRandomPosition()
    {
        bool foundPosition = false;
        int intentos = 0;

        while (foundPosition == false && intentos < 20)
        {
            intentos++;

            Vector3 _position = enemigo.transform.position + Random.insideUnitSphere * enemigo.RangoDeMovimientoRndom;

            if (NavMesh.SamplePosition(_position, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                PosicionObjetivo = hit.position;
                foundPosition = true;
            }
        }

        if (!foundPosition)
        {
            Debug.LogWarning("El enemigo no encontró una posición válida en el NavMesh");
        }
    }
}