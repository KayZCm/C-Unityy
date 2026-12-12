using System;
using UnityEngine;

using UnityEngine.SceneManagement;

public class TelaFim : MonoBehaviour
{
    public GameObject Morte;
    public GameObject Vitoria;
    

  public void MostrarMorte()
    {
        Morte.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void MostrarVitoria()
    {
        Vitoria.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    
    public void Reiniciar()
    {
        Debug.Log("Clicou em reiniciar");
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    void Update()
    {
        if (Time.timeScale == 0f && Input.GetKeyDown(KeyCode.Space))
        {
            Reiniciar();
        }
    }
    public void VitoriaComAtraso(float segundos = 1.5f)
    {
        Invoke("MostrarVitoria", segundos);
        Placar.SomarJogador();
    }
    public void  MorteComAtraso(float segundos = 1.5f)
    {
        Invoke("MostrarMorte", segundos);
        Placar.SomarBot();
    }

}
