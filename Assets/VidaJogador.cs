
using UnityEngine;


public class VidaJogador : MonoBehaviour
{
    public  TelaFim telas;
    public float vida = 100f;
    public float vidaMaxima = 100f;
    public RectTransform BarraVerde;

    public void LevarDano(float dano)
    
    {
        vida -= dano;
        
        BarraVerde.localScale = new Vector3(Mathf.Clamp01(vida / vidaMaxima), 1, 1);

        if (vida <= 0f)
        telas.MorteComAtraso();
    }
    
}
