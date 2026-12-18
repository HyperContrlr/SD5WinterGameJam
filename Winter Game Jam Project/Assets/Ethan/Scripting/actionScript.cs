using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class actionScript : MonoBehaviour
{
    //fair warning, a lot of these comments are not actually about the code

    [SerializeField] private float bufferTime;
    [SerializeField] private GameObject parentObj;
    private bool isPlayer;
    private bool isAttacking;
    private bool wantsToAttack;
    private bool wannaContinueTheCombo;
    private void Start()
    {
        if(parentObj.CompareTag("Player")) isPlayer = true;
        else isPlayer = false;
        //I hate this ai
        //nvfm it's insulting itself to try and finish these code comments this is great
        //whoever finishes this comment 
        //I should probably get back to making the game now
    }
    private void Update()
    {
        //Debug.Log(wantsToAttack);
        if (Input.GetKeyDown(KeyCode.Space))
        {
            WantsToAttack = true;
        }
        if (wantsToAttack && !isAttacking)
        {
            isAttacking = true;
            //fuck off copilot lemme do my shit you asscrack sniffer
        }


    }
    //This is entirely about the buffer system, so fuck outta here unless thats what you're fixing
    public bool WantsToAttack
    {
        get { return wantsToAttack; }
        set
        {
            if (value == wantsToAttack)
                return;

            wantsToAttack = value;
            //this activates only when the fool first flicks to true
            //don't ask me how this works, just don't touch it
            if (wantsToAttack)
            {
                //do the shittingo lingo bingo fringo dingo
                StartCoroutine(IWannaFuckYouUpButIHaveToWait(bufferTime, wantsToAttack));
            }
        }
    }
    IEnumerator IWannaFuckYouUpButIHaveToWait(float bufferTimer, bool theFuckWeWaitingOn)
    {
        yield return new WaitForSeconds(bufferTimer);
        theFuckWeWaitingOn = false;
    }
    //end of buffer system
}
