using TMPro;
using UnityEngine;

public class Placar : MonoBehaviour
{
    public static int vitoriasJogador = 0;
    public static int vitoriasBot = 0;
    public TMP_Text textoPlacar;

    void Start()
    {
        textoPlacar.text = "Você " + vitoriasJogador + " x " + vitoriasBot + " Bot";
    }

    public static void SomarJogador()
    {
        vitoriasJogador++;
    }
    public static void SomarBot()
    {
        vitoriasBot++;
    }
}
