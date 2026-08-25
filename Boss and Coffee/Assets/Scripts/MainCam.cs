using UnityEngine;

public class MainCam : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject player;
    Vector3 playerPos;
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        playerPos = player.transform.position;
        playerPos.z = -10;
        this.transform.position = playerPos;
    }
}
