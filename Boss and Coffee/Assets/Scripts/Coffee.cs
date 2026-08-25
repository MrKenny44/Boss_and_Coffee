using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coffee : MonoBehaviour
{
    private GameObject spawner;
    int coffeHealValue;
    public int spawnRage;
    public void Awake()
    {
        spawner = transform.parent.gameObject;
        Sprite sprite = GetComponent<Sprite>();
        coffeHealValue = 25;
    }

    // Update is called once per frame
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            gameObject.SetActive(false);
            collision.GetComponent<Player_movement>().HealCoffee(coffeHealValue);
            spawner.GetComponent<SpawnerMain>().CoffeeCounter -= 1;
        }
    }

    public bool CheckForSpawn(Vector2 playerpos)
    {
        float x = transform.position.x;
        float y = transform.position.y;
        float playerX = playerpos.x;
        float playerY = playerpos.y;

        if (Mathf.Abs(x - playerX) <= spawnRage && Mathf.Abs(y - playerY) <= spawnRage)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
}
