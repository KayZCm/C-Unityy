using UnityEngine;

public class TrocarArma : MonoBehaviour
{
    public GameObject faca;
    public GameObject arma;
    private bool facaNaMao = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            facaNaMao = !facaNaMao;

            faca.SetActive(facaNaMao);
            arma.SetActive(!facaNaMao);
        }
    }
}
