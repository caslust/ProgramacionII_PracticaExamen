using UnityEngine;

public class Objeto : MonoBehaviour, IInteractable
{
    [Header("Objeto")]
    [SerializeField] InvetarioSO datosObjeto;

    [Header("Inventario")]
    Invetario inventario;

    bool recolectado;

    private void Start()
    {
        inventario = FindAnyObjectByType<Invetario>();
    }

    public void Interac()
    {
        if (recolectado) return;

        if (inventario == null) return;

        bool seGuardo = inventario.AgregarObjeto(datosObjeto);

        if (seGuardo)
        {
            recolectado = true;

            Destroy(gameObject);
        }
    }
}