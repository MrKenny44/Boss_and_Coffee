using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScrollingCam : MonoBehaviour
{
    public GameObject player;
    Vector3 playerPos;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        playerPos = player.transform.position;
        playerPos.z = -10;

        if(Math.Abs(playerPos.y) > 1)
        {
            playerPos.y = Mathf.Sign(playerPos.y);
        }
        this.transform.position = playerPos;
    }
}
