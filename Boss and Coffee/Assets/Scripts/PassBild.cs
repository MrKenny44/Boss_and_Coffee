using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PassBild : MonoBehaviour
{
    SpriteRenderer spriteRendererParent;
    SpriteRenderer spriteRenderer;
    public Sprite[] spritePics;
    private int random;
    public string typ;
    // Start is called before the first frame update
    private void Awake()
    {
        spriteRendererParent = transform.parent.GetComponentInParent<SpriteRenderer>();
        spriteRenderer = this.GetComponent<SpriteRenderer>();
        random = Random.Range(0, spritePics.Length);
    }

    private void Start()
    {
        spriteRenderer.sprite = spritePics[random];
        typ = generateTyp(random);
    }

    private void Update()
    {
        spriteRenderer.sortingLayerID = spriteRendererParent.sortingLayerID;
        spriteRenderer.sortingOrder = spriteRendererParent.sortingOrder + 1;
    }

    public string Typ { get; set; }

    private string generateTyp(int index)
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

}
