using UnityEngine;

public class CameraSeguir : MonoBehaviour
{
    public Transform alvo; 
    public Vector3 distancia;

    void LateUpdate()
    {
        transform.position = alvo.position + distancia;
    }
}
