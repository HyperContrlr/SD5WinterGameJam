using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.ParticleSystem;
public enum States
{
    Following,
    Running,
    Attacking
}

public enum AttackStyles
{
    Forward,
    Left,
    Right,
    Direct
}

public class EnemyController : MonoBehaviour
{
    [SerializeField] public Transform target;

    [SerializeField] public float speed, slerp, distanceToAttack, timeToAttack, run, distanceToDespawn;

    [SerializeField] public float nextWaypointDistance = 3f;

    [SerializeField] private GameObject exclamationPoint, hitBox, blood;

    [SerializeField] public List<GameObject> retreatPoints;
    private Path path;

    private int currentWaypoint = 0;

    private bool reachedEndOfPath = false;

    public Seeker seeker;
    private Rigidbody2D rb;
    private GameObject tempObject;

    private AttackStyles[] attackStylesList = { AttackStyles.Direct, AttackStyles.Forward, AttackStyles.Left, AttackStyles.Right };

    [SerializeField] private States state;

    [SerializeField] private AttackStyles attackStyle;

    [SerializeField] public GameObject chomp, torch, warning;

    [SerializeField] public bool ranged;

    public AudioSource attack;

    public bool doomed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnDestroy()
    {
    }
    void Start()
    {
        seeker = GetComponent<Seeker>();   
        rb = GetComponent<Rigidbody2D>();
        InvokeRepeating("UpdatePath", 0f, .5f);
    }

    void UpdatePath()
    {

        if (seeker.IsDone())
            seeker.StartPath(rb.position, target.position, OnPathComplete);
    }
    void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWaypoint = 0;
        }
    }
    // Update is called once per frame
    void Update()
    {
        //float playerDistance = Vector2.Distance(rb.position, player.gameObject.transform.position);
        //if (playerDistance >= distanceToDespawn)
        //{
            //Destroy(gameObject, 1f);
        //}
    }

    public void Following()
    {
        if (path == null)
        {
            return;
        }

        if (currentWaypoint >= path.vectorPath.Count)
        {
            reachedEndOfPath = true;
            return;
        }
        else
        {
            reachedEndOfPath = false;
        }

        Vector2 direction = ((Vector2)path.vectorPath[currentWaypoint] - rb.position).normalized;

        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, direction * speed, Time.deltaTime * slerp);

        float distance = Vector2.Distance(rb.position, path.vectorPath[currentWaypoint]);

        //float targetDistance = Vector2.Distance(rb.position, player.gameObject.transform.position);

        if (distance < nextWaypointDistance)
        {
            currentWaypoint++;
        }

        /*if (targetDistance <= distanceToAttack)
        {
            state = States.Attacking;
            StartCoroutine(Attack());
        }*/
    }

    /*public IEnumerator Attack()
    {
       
    }*/

    public void Running()
    {

    }
}
