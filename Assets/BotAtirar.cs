using UnityEngine;

public class BotAtirar : MonoBehaviour
{
    public float intervalo = 0.4f;
    public float dano = 50f;
    public Transform alvo;
    public AudioSource fonteSom;
    public AudioClip somTiro;
    public float chanceAcerto = 0.4f;
    public float erroTiro = 0.3f;

    float proximoTiro;

    void Update()
    {
        if (alvo == null || Time.time < proximoTiro) return;

        Vector3 direcao = (alvo.position - transform.position).normalized;

        if (!EnxergaJogador(direcao)) return;

        proximoTiro = Time.time + intervalo;
        TocarSom();
        Disparar(direcao);
    }

    bool EnxergaJogador(Vector3 direcao)
    {
        RaycastHit hit;
        return Physics.Raycast(transform.position, direcao, out hit)
            && hit.collider.GetComponent<VidaJogador>() != null;
    }

    void TocarSom()
    {
        fonteSom.pitch = Random.Range(0.95f, 1.05f);
        fonteSom.PlayOneShot(somTiro);
    }

    void Disparar(Vector3 direcao)
    {
        if (Random.value > chanceAcerto)
            direcao += Random.insideUnitSphere * erroTiro;

        RaycastHit hit;
        if (Physics.Raycast(transform.position, direcao, out hit))
        {
            VidaJogador vida = hit.collider.GetComponent<VidaJogador>();
            if (vida != null) vida.LevarDano(dano);
        }
    }
}