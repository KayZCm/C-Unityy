using UnityEngine;

public class Atirar : MonoBehaviour
{
    public float intervalo = 0.4f;
    public Municao municao;
    public AnimarArma animarArma;
    public AudioSource fonteSom;
    public AudioClip somTiro;
    public AudioClip somVazio;
    public GameObject furoBala;

    float proximoTiro;

    void Update()
    {
        if (Input.GetButtonDown("Fire1") && Time.time >= proximoTiro && municao.PodeAtirar())
        {
            proximoTiro = Time.time + intervalo;
            municao.GastarBala();
            animarArma.Recuar();
            Disparar();
            fonteSom.pitch = Random.Range(0.95f, 1.05f);
            fonteSom.PlayOneShot(somTiro);
        }
        else if (Input.GetButtonDown("Fire1") && municao.PenteVazio && !municao.Recarregando)
        {
            fonteSom.pitch = 1f;
            fonteSom.PlayOneShot(somVazio);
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
            else
            {
                Vector3 posicao = hit.point + hit.normal * 0.01f;
                Quaternion rotacao = Quaternion.LookRotation(-hit.normal);
                GameObject furo = Instantiate(furoBala, posicao, rotacao);
                Destroy(furo, 10f);
            }
        }
    }
}