using UnityEngine;

public class TrocarArma : MonoBehaviour
{
    public PlayerMovimento movimento;
    public Atirar atirar;
    public FacaAtacar facaAtacar;
    public GameObject faca;
    public GameObject arma;
    private bool facaNaMao = false;
    public float velocidadeArma = 3f;
    public float velocidadeFaca = 5f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            facaNaMao = !facaNaMao;

            faca.SetActive(facaNaMao);  
            arma.SetActive(!facaNaMao);
        }
        if (facaNaMao)
        {
            movimento.velocidade = velocidadeFaca;
            atirar.enabled = false;
            facaAtacar.enabled = true;
        }
        else
        {
            movimento.velocidade = velocidadeArma;
            atirar.enabled = true;
            facaAtacar.enabled = false;
        }
    }   

}
