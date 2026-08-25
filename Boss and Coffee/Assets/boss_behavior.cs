using System.Collections;
using UnityEngine;

public class boss_behavior : MonoBehaviour
{

    private Animator animator;
    private bool isFixingCoroutineRunning = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        StartCoroutine(CheckBossAnimation());
    }

    // Update is called once per frame
    void Update()
    {
        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

        if (state.IsName("boss_fixing") && !isFixingCoroutineRunning)
        {
            isFixingCoroutineRunning = true;
            StartCoroutine(Set_fixingfalse());
        }
    }

    private IEnumerator CheckBossAnimation()
    {
        while (true)
        {
            yield return new WaitForSeconds(3f);

            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

            if (state.IsName("Boss_idle"))
            {
                int rand = Random.Range(1, 5);

                if (rand == 1)
                {
                    animator.SetBool("change_to_fixing", true);
                }
            }
        }
    }

    private IEnumerator Set_fixingfalse()
    {
        yield return new WaitForSeconds(1f);
        animator.SetBool("change_to_fixing", false);
        isFixingCoroutineRunning = false;
    }
}
