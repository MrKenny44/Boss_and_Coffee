using System.Collections;
using UnityEngine;

public class Player_movement_Scroller : MonoBehaviour
{
    public float moveSpeed;
    private Vector2 input;
   
    private Rigidbody2D rb2D;

    //private Animator animator;
    public void Start()
    {
        
    }
    public void Awake()
    {
        //animator = GetComponent<Animator>();
        rb2D = GetComponent<Rigidbody2D>();
    }
    // Update is called once per frame
    public void Update()
    {
        input.y = Input.GetAxisRaw("Vertical");
    }

    public void FixedUpdate()
    {
        rb2D.MovePosition(rb2D.position + input * moveSpeed *Time.fixedDeltaTime);
    }

}
