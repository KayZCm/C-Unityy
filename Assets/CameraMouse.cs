
using UnityEngine;

public class CameraMouse : MonoBehaviour
{
    public float sensibilidade = 2f;
    public Transform corpo;
    float rotacaoX;


    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float x = Input.GetAxis("Mouse X") * sensibilidade;
        float y = Input.GetAxis("Mouse Y") * sensibilidade;

        corpo.Rotate( Vector3.up * x);

        rotacaoX -= y;
        rotacaoX = Mathf.Clamp(rotacaoX, -90f, 90f);

        transform.localRotation = Quaternion.Euler(rotacaoX, 0f, 0f);
        if (Input.GetMouseButtonDown(0))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        
    }
}
