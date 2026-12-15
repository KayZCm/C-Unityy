using UnityEngine;

public class FacaAtacar : MonoBehaviour
{
    public float intervaloAtaque = 0.5f;
    public float alcance = 2f;
    public float danoFaca = 100f;
    private float proximoAtaque;
    public float forcaGolpe = 0.4f;
    public float velocidadeRetorno = 8f;
    public Transform faca;
    Vector3 posicaoInicial;
    public AudioClip somAtaque;
    public AudioSource fonteSom;


    void Start()
    {
        posicaoInicial = faca.localPosition;
    }

    void Update()
    {
        if (Input.GetButtonDown("Fire1") && Time.time >= proximoAtaque)
        {
            proximoAtaque = Time.time + intervaloAtaque;
            faca.localPosition = posicaoInicial + new Vector3(0, 0, forcaGolpe);
            fonteSom.pitch = Random.Range(0.95f, 1.05f);
            fonteSom.PlayOneShot(somAtaque);
            Corte();
        }
        faca.localPosition = Vector3.Lerp(faca.localPosition, posicaoInicial, velocidadeRetorno * Time.deltaTime);
    }      

    void Corte()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, alcance))
        {
            VidaAlvo alvo = hit.collider.GetComponent<VidaAlvo>();
            if (alvo != null)
            {
                alvo.LevarDano(danoFaca);
            }
        }
    }
    
}
