
using System.Collections.Generic;
using UnityEngine;

public class Invetario : MonoBehaviour
{
    [Header("Recursos")]
    public int recursos;

    [Header("Inventario")]
    public List<InvetarioSO> objetosInventario = new List<InvetarioSO>();
    public int capacidadMaxima = 4;

    [Header("Equipamiento")]
    public InvetarioSO punos;
    public InvetarioSO armaEquipada;
    public InvetarioSO armaduraEquipada;

    public int indiceArmaEquipada = -1;
    public int indiceArmaduraEquipada = -1;

    [Header("UI")]
    public GameObject panelInventario;
    bool inventarioAbierto;

    private void Start()
    {
        armaEquipada = punos;

        indiceArmaEquipada = -1;
        indiceArmaduraEquipada = -1;

        inventarioAbierto = false;

        if (panelInventario != null)
        {
            panelInventario.SetActive(false);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            inventarioAbierto = !inventarioAbierto;

            if (panelInventario != null)
            {
                panelInventario.SetActive(inventarioAbierto);
            }
        }
    }

    public bool AgregarObjeto(InvetarioSO objeto)
    {
        if (objeto == null) return false;

        if (objetosInventario.Count >= capacidadMaxima)
        {
            Debug.Log("Inventario lleno");
            return false;
        }

        objetosInventario.Add(objeto);

        Debug.Log("Recogiste: " + objeto.nombreObjeto);

        return true;
    }

    public void EquiparObjeto(int indice)
    {
        if (indice < 0 || indice >= objetosInventario.Count)
            return;

        InvetarioSO objeto = objetosInventario[indice];

        if (objeto.tipoEquipamiento == TipoEquipamiento.Arma)
        {
            armaEquipada = objeto;
            indiceArmaEquipada = indice;

            Debug.Log("Arma equipada: " + objeto.nombreObjeto);
        }
        else if (objeto.tipoEquipamiento == TipoEquipamiento.Armadura)
        {
            armaduraEquipada = objeto;
            indiceArmaduraEquipada = indice;

            Debug.Log("Armadura equipada: " + objeto.nombreObjeto);
        }
    }

    public void EquiparPunos()
    {
        if (punos == null) return;

        armaEquipada = punos;
        indiceArmaEquipada = -1;

        Debug.Log("Puños equipados");
    }
}
