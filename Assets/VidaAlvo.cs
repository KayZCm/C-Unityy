
using UnityEngine;


public class VidaAlvo : MonoBehaviour
{
    public float vida = 100f;
    public bool reiniciarAoMorrer;
    public TelaFim telas;
    public float vidaMaxima = 100f;
    public RectTransform barraVerdebot;
    
    public void LevarDano(float dano)
    {
        vida -= dano;

        if (barraVerdebot != null)
        {
            barraVerdebot.localScale = new Vector3(Mathf.Clamp01(vida / vidaMaxima), 1, 1);
        }
        
        if (vida <= 0)
        {
            if (reiniciarAoMorrer)
            {
                telas.VitoriaComAtraso();
            }
            Destroy(gameObject);
        }
        
    }
}
