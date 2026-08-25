using System.Collections;
using UnityEngine;

public class Player_movement : MonoBehaviour
{
    public float moveSpeed;
    public Vector2 input;
    public GameObject levelLoader;
    public int MaxCoffe = 100;
    public int MaxBoss = 100;
    public int curretCoffe;
    public int currentBoss;
    public int damagePerSecond;
    public CoffeeBar coffeeBar;
    public CoffeeBar BossBar;
    private Rigidbody2D rb2D;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private bool taskrange = false;
    private bool damageTaken = false;
    private GameObject currentTask;

    //private Animator animator;
    public void Start()
    {
        curretCoffe = MaxCoffe;
        curretCoffe = DataSaver.playerCoffeValue;
        currentBoss = DataSaver.playerBossValue;
        coffeeBar.SetMaxHealth(MaxCoffe);
        coffeeBar.SetHealth(curretCoffe);
        BossBar.SetMaxHealth(MaxBoss);
        BossBar.SetHealth(currentBoss);
        if (DataSaver.win)
        {
            DataSaver.win = false;
            currentBoss = Heal(25, BossBar, MaxBoss, currentBoss);
        }
    }
    public void Awake()
    {
        //animator = GetComponent<Animator>();
        rb2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        this.transform.localPosition = DataSaver.playerPos;
    }
    // Update is called once per frame
    public void Update()
    {
        input.x = Input.GetAxisRaw("Horizontal");
        input.y = Input.GetAxisRaw("Vertical");

        if (input.x <0)
        {
            spriteRenderer.flipX = true;
        }
        else
        {
            spriteRenderer.flipX = false;
        }
        if (input.x == 0 && input.y == 0)
        {
            animator.SetBool("Movment", false);
        }
        else
        {
            animator.SetBool("Movment", true);
        }

        if (Input.GetKeyDown("space") && taskrange) 
        {
            DataSaver.playerPos = this.transform.localPosition;
            DataSaver.playerCoffeValue = curretCoffe;
            DataSaver.playerBossValue = currentBoss;
            currentTask.GetComponent<aufgabe>().Deactivate();
            LoadLevel();
        }
        StartCoroutine(LossCoffe(damagePerSecond));

    }

    public void FixedUpdate()
    {
        rb2D.MovePosition(rb2D.position + input * moveSpeed *Time.fixedDeltaTime);
    }


    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Task")
        {
            taskrange = false;
        }
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Task")
        {
            taskrange = true;
            currentTask = collision.gameObject;
        }
    }
    IEnumerator LossCoffe(int damage)
    {
        if (!damageTaken)
        {
            damageTaken = true;
            curretCoffe = curretCoffe - damage;
            currentBoss = currentBoss - damage;
            coffeeBar.SetHealth(curretCoffe);
            BossBar.SetHealth(currentBoss);
            yield return new WaitForSeconds(1);
            damageTaken = false;
        }
    }
    public int Heal(int healValue, CoffeeBar bar, int max,int currentvalue)
    {
        if (currentvalue + healValue > max)
        {
            currentvalue = max;
        }
        else
        {
            currentvalue += healValue;
        }

        bar.SetHealth(currentvalue);
        return currentvalue;
    }

    public void HealCoffee(int healValue)
    {
        curretCoffe = Heal(healValue, coffeeBar, MaxCoffe, curretCoffe);
    }

    private void LoadLevel()
    {
        int level_number = Random.Range(1, 3);
        levelLoader.GetComponent<LevelLoader>().LoadLevelNumber(level_number);
    }

}
