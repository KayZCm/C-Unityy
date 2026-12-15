using UnityEngine;
using TMPro;

public class Municao : MonoBehaviour
{
    public Animator animador;
    public TMP_Text textMunicao;
    public int reserva = 68;
    public int tamanhoPente = 12;
    public float tempoRecarga = 1.5f;
    public GameObject maoEsquerda;
    public AudioClip somRecarga;
    public AudioSource fonteSom;
    int balasAtuais;
    int balasRecarregadas;
    float fimRecarga;
    bool recarregando;
    public bool PenteVazio => balasAtuais <= 0;

    public bool Recarregando => recarregando;

    public float Progresso
    {
        get
        {
            if (!recarregando) return 0f;
            return Mathf.Clamp01(1 - (fimRecarga - Time.time) / tempoRecarga);
        }
    }

    void Start()
    {
        balasAtuais = tamanhoPente;
        AtualizarTexto();
    }

    void Update()
    {
        IniciarRecarga();
        FinalizarRecarga();
    }

    public bool PodeAtirar()
    {
        return balasAtuais > 0 && !recarregando;
    }

    public void GastarBala()
    {
        balasAtuais--;
        AtualizarTexto();
    }

    void IniciarRecarga()
    {
        if (Input.GetKeyDown(KeyCode.R) && !recarregando && balasAtuais < tamanhoPente && reserva > 0)
        {
            if (animador != null)
            {
            animador.SetTrigger("Recarregar");
            }
            balasRecarregadas = Mathf.Min(tamanhoPente - balasAtuais, reserva);
            recarregando = true;
            fimRecarga = Time.time + tempoRecarga;
            maoEsquerda.SetActive(false);
            fonteSom.pitch = 1f;
            fonteSom.PlayOneShot(somRecarga);
        }
    }

    void FinalizarRecarga()
    {
        if (recarregando && Time.time >= fimRecarga)
        {
            balasAtuais += balasRecarregadas;
            reserva -= balasRecarregadas;
            recarregando = false;
            AtualizarTexto();
            maoEsquerda.SetActive(true);
        }
    }

    void AtualizarTexto()
    {
        textMunicao.text = balasAtuais + "/" + reserva;
    }
}