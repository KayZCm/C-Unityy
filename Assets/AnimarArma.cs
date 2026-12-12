using UnityEngine;

public class AnimarArma : MonoBehaviour
{
    public Transform Desert;
    public Transform pente;
    public Municao municao;
   
    public float forcaAtirar = 0.3f;
    public float velocidadeRetorno = 2f;

    Vector3 posicaoInicial;
    Vector3 posicaoInicialPente;
    Quaternion rotacaoInicial;

    void Start()
    {
        posicaoInicial = Desert.localPosition;
        posicaoInicialPente = pente.localPosition;
        rotacaoInicial = Desert.localRotation;
    }

    void Update()
    {
        AnimarPente();
        AnimarCorpo();
    }

    void AnimarPente()
    {
        Vector3 destinoPente = posicaoInicialPente;

        if (municao.Recarregando && municao.Progresso < 0.5f)
        {
            destinoPente = posicaoInicialPente + new Vector3(0, -0.2f, 0);
        }

        pente.localPosition = Vector3.Lerp(pente.localPosition, destinoPente, velocidadeRetorno * Time.deltaTime);
    }

    void AnimarCorpo()
    {
        Vector3 destino = posicaoInicial;
        Quaternion destinoRotacao = rotacaoInicial;

        if (municao.Recarregando)
        {
            destino = posicaoInicial + new Vector3(0, 0.2f, 0);
            destinoRotacao = rotacaoInicial * Quaternion.Euler(0f, 0f, -30f);
        }

        Desert.localPosition = Vector3.Lerp(Desert.localPosition, destino, velocidadeRetorno * Time.deltaTime);
        Desert.localRotation = Quaternion.Lerp(Desert.localRotation, destinoRotacao, velocidadeRetorno * Time.deltaTime);
    }

    public void Recuar()
    {
        Desert.localPosition = posicaoInicial + new Vector3(0, 0, -forcaAtirar);
    }
}
