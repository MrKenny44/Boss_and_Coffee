using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Printer : MonoBehaviour
{
    public float health = 100;
    public float damage = 20;
    public GameObject Led;
    public Sprite GreenLed;
    public Camera mainCam; 
    public float shakeStrength;
    public float shakeLength;
    public GameObject levelLoader;

    void Update()
    {
        if (health <= 0)
        {
            Led.GetComponent<SpriteRenderer>().sprite = GreenLed;
            DataSaver.win = true;
            levelLoader.GetComponent<LevelLoader>().LoadMainScene();
        }
    }

    private void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(0))
        {
            TakeDamage();
            StartCoroutine(Shake(shakeLength, shakeStrength));
        }
    }

    private void TakeDamage()
    {
        health -= damage;
    }

    private IEnumerator Shake (float duration, float magnitude)
    {
        Vector3 originalPos = mainCam.transform.localPosition;
        float elapsed = 0.0f;

        while (elapsed < duration)
        {
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            mainCam.transform.localPosition = new Vector3(x, y, originalPos.z);

            elapsed += Time.deltaTime;
            yield return null;
        }

        mainCam.transform.localPosition = originalPos;
    }

}
