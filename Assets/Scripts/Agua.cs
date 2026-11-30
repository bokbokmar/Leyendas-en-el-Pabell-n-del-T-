using UnityEngine;

public class Agua : MonoBehaviour, IInteractuable
{
    [SerializeField] private Maquina maquina;
    [SerializeField] private InventarioJugador inventario;

    public void Interactuar()
    {
        if (!maquina.tieneAgua)
        {
            if (inventario.objetoEnMano.GetComponent<ItemRecogible>().nombreItem == "Agua")
            {
                maquina.tieneAgua = true;
                maquina.objetoAgregado = null;

                maquina.objetoAgregado = inventario.objetoEnMano.GetComponent<ItemRecogible>();
                Destroy(inventario.manoJugador.GetChild(0).gameObject);
                inventario.objetoEnMano = null;
            }
        }
        else
        {
            Debug.Log("Ya tiene Agua");
        }
    }
}
