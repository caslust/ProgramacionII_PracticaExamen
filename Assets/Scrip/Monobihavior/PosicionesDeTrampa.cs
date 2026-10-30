using UnityEngine;

public class PosicionesDeTrampa : MonoBehaviour, IInteractable
{
    public int materialesRecolectados;
    public int materialesMaximos;

    public int dano;

    private Collider colisionTrampa;

    private void Start()
    {
        colisionTrampa = GetComponent<Collider>();
        colisionTrampa.isTrigger = false;
    }

    public void Interac()
    {
        if (materialesRecolectados >= materialesMaximos)
        {
            colisionTrampa.isTrigger = true;
        }
        else
        {
            Debug.Log("Faltan Materiales");
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Enemigo"))
        {
            if (other.TryGetComponent<Enemigo>(out Enemigo enemigo))
            {
                enemigo.vidaEnemigo -= dano;
                if (enemigo.vidaEnemigo<=0)
                {
                    Destroy(enemigo.gameObject);
                }
                 
            }
        }
    }
}