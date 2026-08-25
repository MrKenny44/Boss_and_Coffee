using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public void Start()
    {
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
    }
    public  Animator animator;
    public  float transitionTime;
    public void LoadMainScene()
    {
        StartCoroutine(LoadLevel(0));
    }

    public  void LoadPrinterLvl()
    {
        StartCoroutine(LoadLevel(1));
    }

    public  void LoadSortingLvl()
    {
        StartCoroutine(LoadLevel(2));
    }

    public void LoadLevelNumber(int levelnumber)
    {
        StartCoroutine(LoadLevel(levelnumber));
    }

    IEnumerator LoadLevel(int scene)
    {
        animator.SetTrigger("Start_Fate");

        yield return new WaitForSeconds(transitionTime);

        SceneManager.LoadScene(scene);
    }
}
