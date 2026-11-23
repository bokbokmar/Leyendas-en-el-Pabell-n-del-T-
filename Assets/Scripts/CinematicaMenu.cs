using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class CinematicaMenu : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private VideoPlayer video;          
    
    [SerializeField] private GameObject botonSaltar;    
    [SerializeField] private CamaraMenu camaraMenu;      
    [SerializeField] private CanvasGroup fundido;       

    [Header("Tiempos (segundos)")]
    [SerializeField] private float tiempoInactividad = 15f;
    [SerializeField] private float tiempoOcultarBoton = 3f;
    [SerializeField] private float duracionFundido = 0.8f;
   
    private bool cinematicaActiva;
    private bool transicionando;
    private float temporizadorInactividad;
    private float temporizadorBoton;
    private Vector3 ultimaPosRaton;

    void Start()
    {
        if (video == null) video = Camera.main.GetComponent<VideoPlayer>();

      
        video.audioOutputMode = VideoAudioOutputMode.None;
        video.timeUpdateMode = VideoTimeUpdateMode.UnscaledGameTime;
        video.skipOnDrop = true;
        video.playbackSpeed = 1f;

    

        video.loopPointReached += _ => TerminarCinematica();

       
        fundido.alpha = 1f;
        fundido.blocksRaycasts = true;
        StartCoroutine(RutinaIniciar(false));
    }

    void Update()
    {
        bool ratonSeMovio = (Input.mousePosition - ultimaPosRaton).sqrMagnitude > 0.01f;
        bool hayActividad = Input.anyKey || ratonSeMovio;
        ultimaPosRaton = Input.mousePosition;

        if (transicionando) return;

        if (cinematicaActiva)
        {
            if (ratonSeMovio)
            {
                botonSaltar.SetActive(true);
                temporizadorBoton = tiempoOcultarBoton;
            }
            else if (botonSaltar.activeSelf)
            {
                temporizadorBoton -= Time.unscaledDeltaTime;
                if (temporizadorBoton <= 0f) botonSaltar.SetActive(false);
            }
        }
        else
        {
            if (hayActividad) temporizadorInactividad = 0f;
            else temporizadorInactividad += Time.unscaledDeltaTime;

            if (temporizadorInactividad >= tiempoInactividad)
                IniciarCinematica();
        }

        if (cinematicaActiva && Time.frameCount % 60 == 0)
            Debug.Log($"prep: {video.isPrepared} | play: {video.isPlaying} | frame: {video.frame} | t: {video.time:F2} | clip: {(video.clip != null ? video.clip.name : "NINGUNO")} | enabled: {video.enabled}");
    }

  
    public void IniciarCinematica()
    {
        if (transicionando) return;
        StartCoroutine(RutinaIniciar(true));
    }

   
    public void Saltar()
    {
        TerminarCinematica();
    }

    private void TerminarCinematica()
    {
        if (transicionando || !cinematicaActiva) return;
        StartCoroutine(RutinaTerminar());
    }

    private IEnumerator RutinaIniciar(bool hacerFundidoAEntrada)
    {
        transicionando = true;
        botonSaltar.SetActive(false);

        if (hacerFundidoAEntrada)
            yield return Fundir(1f);

        if (camaraMenu != null) camaraMenu.RegresarInstantaneo();

        video.enabled = true;
        video.Prepare();

        float espera = 0f;
        while (!video.isPrepared && espera < 5f)
        {
            espera += Time.unscaledDeltaTime;
            yield return null;
        }

        if (!video.isPrepared)
            Debug.LogError("El video no se preparó en 5 s. Clip: " + (video.clip != null ? video.clip.name : "NINGUNO"));

        video.Play();
        
        cinematicaActiva = true;
        temporizadorInactividad = 0f;

        yield return Fundir(0f);
        transicionando = false;
    }

    private IEnumerator RutinaTerminar()
    {
        transicionando = true;
        cinematicaActiva = false;
        botonSaltar.SetActive(false);

        yield return Fundir(1f);
        video.Stop();
        video.enabled = false;
        
        temporizadorInactividad = 0f;

        yield return Fundir(0f);
        transicionando = false;
    }

    private IEnumerator Fundir(float alphaFinal)
    {
        fundido.blocksRaycasts = true;

        float alphaInicial = fundido.alpha;
        float t = 0f;
        while (t < duracionFundido)
        {
            t += Time.unscaledDeltaTime;
            fundido.alpha = Mathf.Lerp(alphaInicial, alphaFinal, t / duracionFundido);
            yield return null;
        }

        fundido.alpha = alphaFinal;
        fundido.blocksRaycasts = alphaFinal > 0.5f;
    }
}
