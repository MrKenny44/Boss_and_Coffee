using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class document : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject spawner;
    public LevelLoader levelLoader;
    public int validCollider_1 = 0;
    public int validCollider_2 = 0;
    bool mouseDrag = false;
    public bool interactabil = true;
    bool loose = false;
    private void OnMouseDrag()
    {
        //Debug.Log("Drag");
        mouseDrag = true;
        Vector3 mousePos = Input.mousePosition;
        mousePos = Camera.main.ScreenToWorldPoint(mousePos);
        mousePos.z = 0;
        gameObject.transform.position = mousePos;
    }

    private void OnMouseUp()
    {
        mouseDrag = false;
    }

    private void Update()
    {
        if (!mouseDrag && (validCollider_1 == 3 || validCollider_2 ==3) && interactabil)
        {
            interactabil = false;
            if (validCollider_1 == 3)
            {
                if (transform.GetChild(0).GetComponent<PassBild>().typ != spawner.GetComponent<Spawner>().GetTyp())
                {
                    loose = true;
                }
            }
            else
            {
                if (validCollider_2 == 3)
                {
                    if (transform.GetChild(0).GetComponent<PassBild>().typ == spawner.GetComponent<Spawner>().GetTyp())
                    {
                        loose = true;
                    }
                }
            }
        }

        if (loose)
        {
            levelLoader.GetComponent<LevelLoader>().LoadMainScene();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Destination_1")
        {
            validCollider_1++;
        }
        else
        {
            if ((collision.gameObject.tag == "Destination_2"))
            {
                validCollider_2++;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Destination_1")
        {
            validCollider_1--;
        }
        else
        {
            if ((collision.gameObject.tag == "Destination_2"))
            {
                validCollider_2--;
            }
        }
    }

    public bool GetInteratibel()
    {
        return interactabil;
    }
}