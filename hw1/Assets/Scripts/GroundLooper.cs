using UnityEngine;

public class GroundLooper : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float length = 100f;  

    private void Update()
    {
        if (player == null) return;
        
        if (player.position.z - transform.position.z > length)
        {
            transform.position += new Vector3(0f, 0f, length * 3f);
        }
    }
}
