using UnityEngine;

public class DestroyWallTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Shell"))
        {
            Debug.Log("ShellEnter!");
        }
    }
}
