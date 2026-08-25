using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class aufgabe : MonoBehaviour
{
    private GameObject spawner;
    public int spawnRange;

    public void Awake()
    {
        spawner = transform.parent.gameObject;
    }
    public void Deactivate()
    {
        spawner.GetComponent<SpawnerMain>().TaskCounter--;
        this.gameObject.SetActive(false);
    }
    public bool CheckForSpawn(Vector2 playerpos)
    {
        float x = transform.position.x;
        float y = transform.position.y;
        float playerX = playerpos.x;
        float playerY = playerpos.y;

        if (Mathf.Abs(x - playerX) <= spawnRange && Mathf.Abs(y - playerY) <= spawnRange)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
}
