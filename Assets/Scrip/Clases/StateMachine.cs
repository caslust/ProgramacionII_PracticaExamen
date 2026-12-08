using UnityEngine;

public class StateMachine
{
    public EnemyState EstadoActual;

    public  void Inicializacion(EnemyState nuevoEstado) 
    {
        EstadoActual = nuevoEstado;
        EstadoActual.EstadoEntrada();
    
    }
    public void CambioDeEstado(EnemyState nuevoEstado)
    {
        EstadoActual.EstadoSalida();
        EstadoActual = nuevoEstado;
        EstadoActual.EstadoEntrada();

    }
}
