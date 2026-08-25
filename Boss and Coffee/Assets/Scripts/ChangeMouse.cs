using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeMouse : MonoBehaviour
{
    public Texture2D[] cursorTexture;
    public CursorMode cursorMode = CursorMode.ForceSoftware;
    public Vector2 hotSpot = Vector2.zero;
    bool hitting = false;
    // Start is called before the first frame update
    void Start()
    {
        Cursor.SetCursor(cursorTexture[0], hotSpot, cursorMode);
    }

    private void OnMouseDown()
    {
        Cursor.SetCursor(cursorTexture[1], hotSpot, cursorMode);
    }

    private void OnMouseUp()
    {
        Cursor.SetCursor(cursorTexture[0], hotSpot, cursorMode);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) == true)
        {
            hitting = true;
        }
        if (Input.GetMouseButtonUp(0) == true)
        {
            hitting = false;
        }

        if (hitting)
        {
            Cursor.SetCursor(cursorTexture[1], hotSpot, cursorMode);
        }
        else
        {
            Cursor.SetCursor(cursorTexture[0], hotSpot, cursorMode);
        }
        
    }

    // Update is called once per frame

}
