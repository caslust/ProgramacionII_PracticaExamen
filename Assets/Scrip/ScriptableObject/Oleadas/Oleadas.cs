using UnityEngine;

[CreateAssetMenu(fileName = "Oleadas", menuName = "Scriptable Objects/Oleadas")]
public class Oleadas : ScriptableObject
{
    public int oleada;
    public int cuantosEnemigosahi;
    public TipoEnemigo[] tipoEnemigo;



}
public enum TipoEnemigo
{
    enemigo1,
    enemigo2,
    enemigo3,
}

