using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class EnemyController : MonoBehaviour
{
    [SerializeField] public Transform target;
    [SerializeField] public Enemies enemyData;
    [SerializeField] public float nextWaypointDistance = 3f;
    [SerializeField] public float bpm, slerp, beatInterval, metronome;

    [SerializeField] public int currentBeat;
    [SerializeField] private GameObject hitBox;
    private Path path;

    private int currentWaypoint = 0;

    private bool reachedEndOfPath = false;

    public Seeker seeker;
    private Rigidbody2D rb;
    private GameObject tempObject;

    [SerializeField] public bool isAttacking;

    [SerializeField] public GameObject player;
    public AudioSource attack;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnDestroy()
    {
    }
    void Start()
    {
        if (enemyData.type == Enemies.AttackType.Half)
        {
            bpm = bpm / 2;
        }
        beatInterval = 60f / bpm;
        player = GameObject.FindGameObjectWithTag("Player");
        target = player.transform;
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
        rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, enemyData.maxSpeed);
        Metronome();
        float playerDistance = Vector2.Distance(rb.position, player.gameObject.transform.position);
        Following();
        if (enemyData.health <= 0)
        {
            Destroy(gameObject);
        }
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

        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, direction * enemyData.speed, Time.deltaTime * slerp);

        float distance = Vector2.Distance(rb.position, path.vectorPath[currentWaypoint]);

        float targetDistance = Vector2.Distance(rb.position, player.gameObject.transform.position);

        if (distance < nextWaypointDistance)
        {
            currentWaypoint++;
        }
    }

    public void Attack()
    {
        float targetDistance = Vector2.Distance(rb.position, player.gameObject.transform.position);
        if (targetDistance <= enemyData.distanceToAttack && isAttacking == true)
        {
            if (!enemyData.isRanged)
            {
                hitBox.SetActive(true);
                if (enemyData.type != Enemies.AttackType.Whole)
                StartCoroutine(AttackBuffer());
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
            }
        }
    }

    public IEnumerator AttackBuffer()
    {
        yield return new WaitForSeconds(enemyData.hitboxHeldTime);
        hitBox.SetActive(false);
        isAttacking = false;
    }
    public void Metronome()
    {
        metronome += Time.deltaTime;

        if (metronome >= beatInterval)
        {
            if (enemyData.type == Enemies.AttackType.Whole)
            {
                metronome -= beatInterval;
                if (currentBeat < enemyData.maxBeats)
                {
                    currentBeat += enemyData.beatIncrease;
                }
                if (currentBeat >= enemyData.maxBeats && !isAttacking)
                {
                    isAttacking = true;
                    Attack();
                    currentBeat = 0;
                }
                else if (currentBeat >= enemyData.maxBeats && isAttacking)
                {
                    hitBox.SetActive(false);
                    isAttacking = false;
                    currentBeat = 0;
                }
            }
            else
            {
                metronome -= beatInterval;
                currentBeat += enemyData.beatIncrease;
                if (currentBeat >= enemyData.maxBeats)
                {
                    isAttacking = true;
                    Attack();
                    currentBeat = 0;
                }
            }
        }
    }
}
