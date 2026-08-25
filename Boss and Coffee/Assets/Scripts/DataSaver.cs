using UnityEngine;

public class DataSaver : MonoBehaviour
{
    public static Vector2 playerPos = new Vector2(-26.5f, 3);
    public static int playerCoffeValue = 100;
    public static int playerBossValue =100;
    public static bool[] Tasks = new bool[10];
    public static bool win = false;

    public static int[] activeCoffe = new int[3];
    public static int[] activeTasks = new int[3];
}
