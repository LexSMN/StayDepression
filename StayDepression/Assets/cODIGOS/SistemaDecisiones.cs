using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SistemaDecisiones : MonoBehaviour
{
    public static int puntaje = 0; // Sube con Opción A, baja con Opción B

    [Header("Botones del Canvas")]
    public GameObject botonA;
    public TextMeshProUGUI textoBotonA;
    public GameObject botonB;
    public TextMeshProUGUI textoBotonB;

    [Header("Textos de esta escena")]
    public string opcionA = "Texto de la Opción A";
    [TextArea(2, 4)]
    public string[] respuestaA;

    public string opcionB = "Texto de la Opción B";
    [TextArea(2, 4)]
    public string[] respuestaB;

    [Header("¿Es el último capítulo antes del final?")]
    public bool cargarFinalAlTerminar = false;

    private bool esperandoDecision = false;
    private bool dialogoYaIniciado = false;
    private bool decisionTomada = false;

    void Start()
    {
        if (botonA != null) botonA.SetActive(false);
        if (botonB != null) botonB.SetActive(false);
    }

    void Update()
    {
        GameObject panel = DialogueManager.Instance.panelDialogo;

        // Detecta cuando empieza la conversación
        if (panel.activeSelf && !decisionTomada)
        {
            dialogoYaIniciado = true;
        }

        // Cuando termina la conversación previa, muestra los botones de decisión
        if (dialogoYaIniciado && !panel.activeSelf && !esperandoDecision && !decisionTomada)
        {
            MostrarOpciones();
        }

        // Si es el capítulo final y ya terminó de leerse la respuesta, manda al Final A o B
        if (decisionTomada && cargarFinalAlTerminar && !panel.activeSelf)
        {
            cargarFinalAlTerminar = false;
            if (puntaje >= 0)
                SceneManager.LoadScene("FinalA");
            else
                SceneManager.LoadScene("FinalB");
        }
    }

    void MostrarOpciones()
    {
        esperandoDecision = true;
        if (textoBotonA != null) textoBotonA.text = opcionA;
        if (textoBotonB != null) textoBotonB.text = opcionB;
        botonA.SetActive(true);
        botonB.SetActive(true);
    }

    public void ClicOpcionA()
    {
        puntaje++;
        CerrarOpcionesYLanzar(respuestaA);
    }

    public void ClicOpcionB()
    {
        puntaje--;
        CerrarOpcionesYLanzar(respuestaB);
    }

    void CerrarOpcionesYLanzar(string[] dialogoRespuesta)
    {
        esperandoDecision = false;
        decisionTomada = true;
        botonA.SetActive(false);
        botonB.SetActive(false);
        DialogueManager.Instance.IniciarDialogo(dialogoRespuesta);
    }
}