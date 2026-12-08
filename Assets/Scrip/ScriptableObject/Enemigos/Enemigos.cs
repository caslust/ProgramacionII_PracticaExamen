using UnityEngine;

[CreateAssetMenu(fileName = "Enemigos", menuName = "Scriptable Objects/Enemigos")]
public class Enemigos : ScriptableObject
{
    public TipoEnemigo tipoEnemigo;

    public float Vida;
    public float velocidad;
    public float daño;
}
