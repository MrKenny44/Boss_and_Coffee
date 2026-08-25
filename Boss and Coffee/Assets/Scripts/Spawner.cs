using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject spawnable;
    public int spawncounter;
    public Vector2 spawnArea;
    private GameObject[] gameObjectArraySpawned;
    private int index;
    public LevelLoader levelLoader;

    // Start is called before the first frame update
    void Start()
    {
        gameObjectArraySpawned = spawn();
        index = Random.Range(0, 3);
    }

    // Update is called once per frame
    void Update()
    {
        int i = checkHighest();
        if (gameObjectArraySpawned[0] == null)
        {
            DataSaver.win = true;
            levelLoader.LoadMainScene();
        }
        if (gameObjectArraySpawned[i] != null)
        {
            gameObjectArraySpawned[i].GetComponent<BoxCollider2D>().enabled = true;

            if (gameObjectArraySpawned[i].GetComponent<document>().GetInteratibel() == false)
            {
                gameObjectArraySpawned[i].GetComponent<BoxCollider2D>().enabled = false;
                gameObjectArraySpawned[i].GetComponent<SpriteRenderer>().sortingOrder = gameObjectArraySpawned[i].GetComponent<SpriteRenderer>().sortingOrder * -1;
                gameObjectArraySpawned[i] = null;
            }
        }
    }

    private GameObject[] spawn()
    {
        SpriteRenderer tempSpriteRenderer;
        GameObject[] currentlySpawned = new GameObject[spawncounter];

        for (int i = 0; i <= spawncounter-1; i++)
        {
            currentlySpawned[i] = Instantiate(spawnable, spawnArea, Quaternion.identity);
            currentlySpawned[i].name = "Paper" + i;
            currentlySpawned[i].GetComponent<document>().spawner = this.gameObject;
            currentlySpawned[i].GetComponent<document>().levelLoader = this.levelLoader;
            tempSpriteRenderer = currentlySpawned[i].GetComponent<SpriteRenderer>();
            tempSpriteRenderer.sortingOrder = i *2;
        }
        return currentlySpawned;
    }

    private int checkHighest()
    {
        int tempSortingOrder = -10;
        int j = 0;
        for (int i = 0; i < gameObjectArraySpawned.Length; i++)
        {
            if (gameObjectArraySpawned[i] != null)
            {
                if (gameObjectArraySpawned[i].GetComponent<SpriteRenderer>().sortingOrder > tempSortingOrder)
                {
                    j = i;
                }
            }
        }
        return j;
    }

    public void deleteActiveArrayEntry()
    {
        gameObjectArraySpawned[checkHighest()] = null;
    }

    public string GetTyp()
    {
        switch (index)
        {
            case 0:
                return "strange";
            case 1:
                return "human";
            case 2:
                return "animal";
            default:
                return "error";
        }
    }

    public int GetIndex()
    {
        return index;
    }
}
