using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PresentacionYObjetivo : MonoBehaviour
{
    [Header("1. Imagen exterior del lugar (Opcional)")]
    public Image imagenExteriorUI;
    public Sprite spriteLugarExterior; // Ej: CASA, Escuela, DiscotecaFu
    public float segundosExterior = 2.0f;
    public float duracionFundido = 0.8f;

    [Header("2. Diálogo de esta escena")]
    public ActivadorDialogo dialogoEscena;

    [Header("3. Objetivo al terminar el diálogo")]
    public TextMeshProUGUI textoObjetivoUI;
    public string mensajeObjetivo = "Ve a la escuela";

    private bool dialogoIniciado = false;
    private bool objetivoMostrado = false;

    void Start()
    {
        if (textoObjetivoUI != null)
            textoObjetivoUI.gameObject.SetActive(false);

        if (spriteLugarExterior != null && imagenExteriorUI != null)
        {
            if (dialogoEscena != null) dialogoEscena.iniciarAlComenzarEscena = false;
            StartCoroutine(SecuenciaEntrada());
        }
        else
        {
            dialogoIniciado = true;
        }
    }

    IEnumerator SecuenciaEntrada()
    {
        imagenExteriorUI.sprite = spriteLugarExterior;
        imagenExteriorUI.color = Color.white;
        imagenExteriorUI.gameObject.SetActive(true);

        // 1. Mantiene la imagen exterior visible
        yield return new WaitForSeconds(segundosExterior);

        // 2. Oscurece la imagen de la casa/lugar poco a poco hacia negro
        float t = 0f;
        while (t < duracionFundido)
        {
            t += Time.deltaTime;
            imagenExteriorUI.color = Color.Lerp(Color.white, Color.black, t / duracionFundido);
            yield return null;
        }

        // 3. Desvanece el negro para revelar el interior de la escena
        t = 0f;
        Color negroTransparente = new Color(0f, 0f, 0f, 0f);
        while (t < duracionFundido)
        {
            t += Time.deltaTime;
            imagenExteriorUI.color = Color.Lerp(Color.black, negroTransparente, t / duracionFundido);
            yield return null;
        }

        imagenExteriorUI.gameObject.SetActive(false);
        imagenExteriorUI.color = Color.white; // Restaura el color para la siguiente escena
        dialogoIniciado = true;

        if (dialogoEscena != null && dialogoEscena.dialogos.Length > 0)
        {
            DialogueManager.Instance.IniciarDialogo(dialogoEscena.dialogos);
        }
    }

    void Update()
    {
        if (!dialogoIniciado || objetivoMostrado || string.IsNullOrEmpty(mensajeObjetivo)) return;

        bool panelAbierto = DialogueManager.Instance.panelDialogo.activeSelf;
        SistemaDecisiones decision = FindFirstObjectByType<SistemaDecisiones>();
        bool botonesAbiertos = decision != null && (decision.botonA.activeSelf || decision.botonB.activeSelf);

        if (!panelAbierto && !botonesAbiertos)
        {
            objetivoMostrado = true;
            if (textoObjetivoUI != null)
            {
                textoObjetivoUI.text = "Objetivo: " + mensajeObjetivo;
                textoObjetivoUI.gameObject.SetActive(true);
            }
        }
    }
}