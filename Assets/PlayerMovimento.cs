
using UnityEngine;

public class PlayerMovimento : MonoBehaviour
{
    public float velocidade = 5f;
    public float gravidade = -9.81f;
    public float alturaPulo = 2f; 
    float velocidadeQueda;
    CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        if (controller.isGrounded)
        {
            velocidadeQueda = -2f;
        }
        if (controller.isGrounded && Input.GetButtonDown("Jump"))
        {
            velocidadeQueda = Mathf.Sqrt(alturaPulo * -2f * gravidade);

        }
        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * velocidade * Time.deltaTime);
        velocidadeQueda += gravidade * Time.deltaTime;

        controller.Move(new Vector3(0, velocidadeQueda, 0) * Time.deltaTime);

    }
}
