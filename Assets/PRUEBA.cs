using UnityEngine;

public class PRUEBA : MonoBehaviour, IInteractuable
{
    [SerializeField] private Animator anim;

    private void Start()
    {
        anim = GetComponent<Animator>();
    }

    public void Interactuar()
    {
        Debug.Log("Prueba");
        if (anim.GetBool("Activado"))
        {
            anim.SetBool("Activado", false);
        }
        else
        {
            anim.SetBool("Activado", true);
        }
            anim.SetBool("Activa2", true);
    }
}
