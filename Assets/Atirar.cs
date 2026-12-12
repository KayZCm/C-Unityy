using UnityEngine;

public class Atirar : MonoBehaviour
{
    public float intervalo = 0.4f;
    public Municao municao;
    public AnimarArma animarArma;

    float proximoTiro;

    void Update()
    {
        if (Input.GetButtonDown("Fire1") && Time.time >= proximoTiro && municao.PodeAtirar())
        {
            proximoTiro = Time.time + intervalo;
            municao.GastarBala();
            animarArma.Recuar();
            Disparar();
        }
    }

    void Disparar()
    {
        RaycastHit hit;

        if (Physics.Raycast(transform.position, transform.forward, out hit))
        {
            VidaAlvo alvo = hit.collider.GetComponent<VidaAlvo>();

            if (alvo != null)
            {
                alvo.LevarDano(50f);
            }
        }
    }
}