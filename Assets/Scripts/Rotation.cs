using Unity.VisualScripting;
using UnityEngine;

public class Rotation : MonoBehaviour
{
    [SerializeField] float speed = 3f;
    void Update()
    {
        gameObject.transform.Rotate(new Vector3(0,0,1), Time.deltaTime * speed);
    }
}
