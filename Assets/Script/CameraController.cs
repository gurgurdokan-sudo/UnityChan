using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform player;
    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = player.position + (-player.forward * 3.0f) + (player.up * 1.0f);
        transform.LookAt(player.position + Vector3.up);
    }
}
