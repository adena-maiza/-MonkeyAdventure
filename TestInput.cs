using UnityEngine;

public class TestInput : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKey(KeyCode.A))
        {
            Debug.Log("A DITEKAN");
        }
        if (Input.GetKey(KeyCode.D))
        {
            Debug.Log("D DITEKAN");
        }
    }
}