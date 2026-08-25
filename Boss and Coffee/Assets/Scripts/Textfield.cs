using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Textfield : MonoBehaviour
{
    public GameObject spawner;
    public Sprite[] sprites;
    private SpriteRenderer spriteRenderer;
    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = sprites[spawner.GetComponent<Spawner>().GetIndex()];
    }

    // Update is called once per frame

}
