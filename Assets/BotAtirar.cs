using UnityEngine;

public class BotAtirar : MonoBehaviour
{
    public float intervalo = 0.4f;
    public float dano = 50f;
    float proximoTiro;
    public Transform alvo;

    void Update()
    {
        if (alvo != null)
        {
            Vector3 direcao = alvo.position - transform.position;
            RaycastHit hit;

            if (Physics.Raycast(transform.position, direcao, out hit))
            {
                VidaJogador vida = hit.collider.GetComponent<VidaJogador>();

                if (vida != null && Time.time >= proximoTiro)
                {
                    proximoTiro = Time.time + intervalo;
                    vida.LevarDano(dano);
                }
            }
        }
    }
}
