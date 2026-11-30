using System.Collections;
using UnityEngine;

public class Maquina : MonoBehaviour, IInteractuable
{
    [SerializeField] private bool teListo;
    [SerializeField] private bool estaRotando;
    public float tiempoPreparacion;
    public GameObject tazaTeVerde;
    public GameObject tazaTeBlanco;
    public GameObject tazaTeRojo;
    public bool tieneAgua;
    [SerializeField] private bool tieneHojas;
    [SerializeField] private ItemRecogible hojasEnMaquina;
    [SerializeField] private InventarioJugador inventario;
    public ItemRecogible objetoAgregado;
    [SerializeField] private Transform puntoTaza;
    [SerializeField] private GameObject imagen;
    [SerializeField] private Transform palanca;
    [SerializeField] private Transform valvula1;
    [SerializeField] private Transform valvula2;
    [SerializeField] private Transform valvula3;

    public void Interactuar()
    {
        if (inventario.objetoEnMano != null)
        {
            objetoAgregado = inventario.objetoEnMano.GetComponent<ItemRecogible>();
            Destroy(inventario.manoJugador.GetChild(0).gameObject);
            inventario.objetoEnMano = null;
        }
        else if (inventario.objetoEnMano == null && !tieneHojas && !tieneAgua)
        {
            Debug.Log("Primero trae algo");
            return;
        }

        if (tieneAgua && tieneHojas)
        {
            HacerTe();
        }
        else
        {
            switch (objetoAgregado.nombreItem)
            {
                case "hojaBlanca":
                    {
                        if (!tieneHojas)
                        {
                            Debug.Log("Te " + objetoAgregado.nombreItem + " agregado");
                            hojasEnMaquina = objetoAgregado;
                            objetoAgregado = null;
                            tieneHojas = true;

                            StartCoroutine(Rotar(valvula3));
                        }
                        else
                        {
                            Debug.Log("Ya tiene " + hojasEnMaquina.nombreItem);
                        }

                        break;
                    }

                case "hojaRoja":
                    {
                        if (!tieneHojas)
                        {
                            Debug.Log("Te " + objetoAgregado.nombreItem + " agregado");
                            hojasEnMaquina = objetoAgregado;
                            objetoAgregado = null;
                            tieneHojas = true;
                        }
                        else
                        {
                            Debug.Log("Ya tiene " + hojasEnMaquina.nombreItem);
                        }

                        break;
                    }

                case "hojaVerde":
                    {
                        if (!tieneHojas)
                        {
                            Debug.Log("Te " + objetoAgregado.nombreItem + " agregado");
                            hojasEnMaquina = objetoAgregado;
                            objetoAgregado = null;
                            tieneHojas = true;
                        }
                        else
                        {
                            Debug.Log("Ya tiene " + hojasEnMaquina.nombreItem);
                        }

                        break;
                    }
            }
        }

        if (teListo)
        {
            SacarTe();
        }

    }

    public void HacerTe()
    {
        StartCoroutine(Espera(tiempoPreparacion));
    }

    public void SacarTe()
    {
        switch (hojasEnMaquina.nombreItem)
        {
            case "hojaBlanca":
                {
                    GameObject clon = Instantiate(tazaTeBlanco, puntoTaza.transform.position, puntoTaza.transform.rotation);
                    clon.GetComponent<ItemRecogible>().inventario = inventario;
                    //StartCoroutine(Rotar(valvula3));
                    break;
                }

            case "hojaVerde":
                {
                    GameObject clon = Instantiate(tazaTeVerde, puntoTaza.transform.position, puntoTaza.transform.rotation);
                    clon.GetComponent<ItemRecogible>().inventario = inventario;
                    break;
                }

            case "hojaRoja":
                {
                    GameObject clon = Instantiate(tazaTeRojo, puntoTaza.transform.position, puntoTaza.transform.rotation);
                    clon.GetComponent<ItemRecogible>().inventario = inventario;
                    break;
                }
        }
        teListo = false;
        StartCoroutine(Rotar(palanca));
        imagen.SetActive(false);
        hojasEnMaquina = null;
        objetoAgregado = null;
        tieneAgua = false;
        tieneHojas = false;
        Debug.Log("TE LISTO");
    }

    IEnumerator Espera(float tiempo)
    {
        yield return new WaitForSeconds(tiempo);
        teListo = true;
        tieneAgua = false;
        tieneHojas = false;
        imagen.SetActive(true);
    }

    IEnumerator Rotar(Transform objetoARotar)
    {
        estaRotando = true;
        Quaternion rotacionInicial = objetoARotar.transform.rotation;
        Vector3 eje = objetoARotar.right * -1;
        Quaternion rotacionFinal;
        int velocidad = 60;
        if (objetoARotar == valvula1 || objetoARotar == valvula2 || objetoARotar == valvula3)
        {
            rotacionFinal = rotacionInicial * Quaternion.Euler(eje.normalized * 45f);
        }
        else
        {
            velocidad = 200;
            rotacionFinal = rotacionInicial * Quaternion.Euler(eje.normalized * -90f);
        }

        while (Quaternion.Angle(objetoARotar.transform.rotation, rotacionFinal) > 0.01f)
        {
            objetoARotar.transform.rotation = Quaternion.RotateTowards(objetoARotar.transform.rotation, rotacionFinal, velocidad * Time.deltaTime); //Velocidad de rotacion * Time.deltaTime
            yield return null; // Espera al siguiente frame
        }
        estaRotando = false;
    }
}