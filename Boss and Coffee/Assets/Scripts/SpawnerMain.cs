using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnerMain : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject Coffee;
    public GameObject Task;

    public GameObject[] possibleCoffeePos;
    public GameObject[] possibleTaskPos;

    public GameObject player;

    int index;
    public int CoffeeCounter { get; set; }
    public int TaskCounter { get; set; }
    void Start()
    {
        index = transform.childCount;
        LoadActiveCoffee();
        LoadActiveTasks();
        SpawnObjects();
    }

    private void Update()
    {
        SpawnObjects();
        SafeActiveCoffee();
        SafeActiveTask();
    }

    // Update is called once per frame

    public void SpawnObjects()
    {
        int coffeeInum = 3 - CoffeeCounter;
        int taskInum = 3 - TaskCounter;
        int coffeeRandom;
        int TaskRandom;

        //Spawn Coffee
        for (int i = 0; i <= coffeeInum -1; i++)
        {
            coffeeRandom = Random.Range(0, possibleCoffeePos.Length);
            if (possibleCoffeePos[coffeeRandom].activeSelf)
            {
                if (i > 0)
                {
                    i--;
                }
            }
            else
            {
                if (possibleCoffeePos[coffeeRandom].GetComponent<Coffee>().CheckForSpawn(player.GetComponent<Transform>().position))
                {
                    possibleCoffeePos[coffeeRandom].SetActive(true);
                    CoffeeCounter++;
                }
            }
        }

        //Spawn Tasks
        for (int i = 0; i <= taskInum - 1; i++)
        {
            TaskRandom = Random.Range(0, possibleTaskPos.Length);
            if (possibleTaskPos[TaskRandom].activeSelf)
            {
                if (i > 0)
                {
                    i--;
                }
            }
            else
            {
                if (possibleTaskPos[TaskRandom].GetComponent<aufgabe>().CheckForSpawn(player.GetComponent<Transform>().position))
                {
                    possibleTaskPos[TaskRandom].SetActive(true);
                    TaskCounter++;
                }
            }
        }
    }

    private void SafeActiveCoffee()
    {
        int index = 0;
        int j = 0;

        foreach (GameObject coffee in possibleCoffeePos)
        {
            if (coffee.activeSelf)
            {
                DataSaver.activeCoffe[j] = index;
                j++;
            }
            index++;
        }
    }

    private void SafeActiveTask()
    {
        int index = 0;
        int j = 0;

        foreach (GameObject task in possibleTaskPos)
        {
            if (task.activeSelf)
            {
                DataSaver.activeTasks[j] = index;
                j++;
            }
            index++;
        }
    }

    public void LoadActiveTasks()
    {
        foreach (int task in DataSaver.activeTasks)
        {
            if (possibleTaskPos[task].GetComponent<aufgabe>().CheckForSpawn(player.GetComponent<Transform>().position))
            {
                possibleTaskPos[task].SetActive(true);
                TaskCounter++;
            }
        }
    }

    public void LoadActiveCoffee()
    {
        foreach (int coffee in DataSaver.activeCoffe)
        {
            if (possibleCoffeePos[coffee].GetComponent<Coffee>().CheckForSpawn(player.GetComponent<Transform>().position))
            {
                possibleCoffeePos[coffee].SetActive(true);
                CoffeeCounter++;
            }
        }
    }
}
