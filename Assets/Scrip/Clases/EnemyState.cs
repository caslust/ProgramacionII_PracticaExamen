using UnityEngine;

public class EnemyState
{
    public Enemigo enemigo;
    public  StateMachine stateMachine;
    public virtual void EstadoEntrada() { }
    public virtual void EstadoSalida() { }
    public virtual void FrameUpdate() { }

    public EnemyState(Enemigo _enemigo, StateMachine _stateMachine)
    {
        this.enemigo = _enemigo;
        this.stateMachine = _stateMachine;

    }
} 
