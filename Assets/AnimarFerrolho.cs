using UnityEngine;

public class AnimarFerrolho : MonoBehaviour
{
    public float distanciaRecuo = 1f;
    public float velocidadeVolta = 15f;

    private Vector3 posicaoOriginal;
    private Vector3 posicaoRecuada;
    void Start()
    {
        posicaoOriginal = transform.localPosition;
        posicaoRecuada = posicaoOriginal + Vector3.back * distanciaRecuo;
    }

    void Update()
    {
        transform.localPosition = Vector3.Lerp(transform.localPosition, posicaoOriginal, velocidadeVolta * Time.deltaTime);
    }
    public void Recuar()
    {
        transform.localPosition = posicaoRecuada;
       
    }
}