

using UnityEngine;
using UnityEngine.AI;

public class PerseguirJogador : MonoBehaviour
{
    public Transform alvo;
    public float alcanceVisao = 25f;
    public float raioPatrulha = 25f;
    public float anguloVisao = 60f;
    public float intervaloPatrulha = 4f;
    float proximoSorteio;
    NavMeshAgent bot;
    

    void Start()
    {
        bot = GetComponent<NavMeshAgent>();
    }

    bool EnxergaJogador()
    {
        Vector3 direcao = alvo.position - transform.position;
        
        if (direcao.magnitude > alcanceVisao)
        {
            return false;
        }

        RaycastHit hit;

        if (Physics.Raycast(transform.position, direcao, out hit))
        {
            VidaJogador vida = hit.collider.GetComponent<VidaJogador>();
            if (vida != null)
            {
                return true;
            }
           
        }
                return false;
    }
    void Update()
    {
        if (alvo != null)
        
            if(EnxergaJogador())
           {
            bot.SetDestination(alvo.position);
            transform.LookAt(alvo.position);
           }
        
        else
        {
            if (Time.time >= proximoSorteio)
            {
                proximoSorteio = Time.time + intervaloPatrulha;
            
                Vector3 ponto = transform.position + Random.insideUnitSphere * raioPatrulha;
                NavMeshHit navHit;

                if (NavMesh.SamplePosition(ponto, out navHit, raioPatrulha, NavMesh.AllAreas))
                {
                    bot.SetDestination(navHit.position);
                }
            }
        }
    }
}
