
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventarioUi : MonoBehaviour
{
    [Header("Inventario")]
    public Invetario inventario;

    [Header("Casillas")]
    public TMP_Text[] casillas;
    public Image[] imagenesCasillas;

    [Header("Puños")]
    public TMP_Text textoPunos;
    public Image imagenPunos;

    private void Start()
    {
        if (inventario == null)
        {
            inventario = FindAnyObjectByType<Invetario>();
        }

        ActualizarInventario();
    }

    private void Update()
    {
        ActualizarInventario();
    }

    public void ActualizarInventario()
    {
        if (inventario == null) return;

        for (int i = 0; i < casillas.Length; i++)
        {
            if (casillas[i] == null) continue;

            if (i < inventario.objetosInventario.Count)
            {
                InvetarioSO objeto = inventario.objetosInventario[i];

                casillas[i].text = objeto.nombreObjeto;

                if (i < imagenesCasillas.Length &&
                    imagenesCasillas[i] != null)
                {
                    if (i == inventario.indiceArmaEquipada ||
                        i == inventario.indiceArmaduraEquipada)
                    {
                        imagenesCasillas[i].color = Color.green;
                    }
                    else
                    {
                        imagenesCasillas[i].color = Color.white;
                    }
                }
            }
            else
            {
                casillas[i].text = "Vacío";

                if (i < imagenesCasillas.Length &&
                    imagenesCasillas[i] != null)
                {
                    imagenesCasillas[i].color = Color.white;
                }
            }
        }

        // Casilla de los puños
        if (inventario.punos != null &&
            textoPunos != null &&
            imagenPunos != null)
        {
            textoPunos.text = inventario.punos.nombreObjeto;

            if (inventario.indiceArmaEquipada == -1)
            {
                imagenPunos.color = Color.green;
            }
            else
            {
                imagenPunos.color = Color.white;
            }
        }
    }

    public void PresionarCasilla(int indice)
    {
        if (inventario == null) return;

        if (indice < 0 ||
            indice >= inventario.objetosInventario.Count)
            return;

        inventario.EquiparObjeto(indice);

        ActualizarInventario();
    }

    public void PresionarPunos()
    {
        if (inventario == null) return;

        inventario.EquiparPunos();

        ActualizarInventario();
    }
}
