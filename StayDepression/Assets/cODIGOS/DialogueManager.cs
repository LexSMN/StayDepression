using System.Collections;
using UnityEngine;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("Referencias UI")]
    public GameObject panelDialogo;
    public TextMeshProUGUI textoUI;
    public float velocidadEscritura = 0.04f;

    private string[] lineas;
    private int indice;
    private bool escribiendo = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        if (panelDialogo != null)
            panelDialogo.SetActive(false);
    }

    void Update()
    {
        if (!panelDialogo.activeSelf) return;

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0))
        {
            if (escribiendo)
            {
                StopAllCoroutines();
                textoUI.text = lineas[indice];
                escribiendo = false;
            }
            else
            {
                SiguienteLinea();
            }
        }
    }

    public void IniciarDialogo(string[] nuevasLineas)
    {
        lineas = nuevasLineas;
        indice = 0;
        panelDialogo.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(EscribirLinea());
    }

    IEnumerator EscribirLinea()
    {
        escribiendo = true;
        textoUI.text = "";
        foreach (char letra in lineas[indice].ToCharArray())
        {
            textoUI.text += letra;
            yield return new WaitForSeconds(velocidadEscritura);
        }
        escribiendo = false;
    }

    
        void SiguienteLinea()
    {
        if (indice < lineas.Length - 1)
        {
            indice++;
            StartCoroutine(EscribirLinea());
        }
        else
        {
            panelDialogo.SetActive(false);
        }
    }
}