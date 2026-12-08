using UnityEngine;

public class ActivadorDialogo : MonoBehaviour
{
    [TextArea(2, 5)]
    public string[] dialogos;

    [Header("Opciones de activación")]
    public bool iniciarAlComenzarEscena = false;
    public bool requiereTecla = true;
    public KeyCode teclaInteraccion = KeyCode.E;

    private bool jugadorCerca = false;
    private bool yaSeMostro = false;

    void Start()
    {
        if (iniciarAlComenzarEscena && dialogos.Length > 0)
        {
            DialogueManager.Instance.IniciarDialogo(dialogos);
            yaSeMostro = true;
        }
    }

    void Update()
    {
        if (jugadorCerca && requiereTecla && Input.GetKeyDown(teclaInteraccion))
        {
            DialogueManager.Instance.IniciarDialogo(dialogos);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = true;
            if (!requiereTecla && !yaSeMostro)
            {
                DialogueManager.Instance.IniciarDialogo(dialogos);
                yaSeMostro = true;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            jugadorCerca = false;
        }
    }
}