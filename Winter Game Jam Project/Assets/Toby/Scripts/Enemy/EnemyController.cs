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
    [SerializeField] public float bpm, beatInterval, metronome, health;
    [SerializeField] public AudioSource hurt, attack, move;
    [SerializeField] public int currentBeat;
    [SerializeField] public List<GameObject> hitboxes;
    private Path path;

    private int currentWaypoint = 0;

    private bool reachedEndOfPath = false;

    public Seeker seeker;
    private Rigidbody2D rb;
    private GameObject tempObject;

    [SerializeField] public bool isAttacking;

    [SerializeField] public GameObject player;

    [SerializeField] public GameObject enemyToSpawn;
    [SerializeField] public Vector3 offset, offset2;
    [ContextMenu("Kill")]
    public void Kill()
    {
        health = 0;
    }
    void OnDestroy()
    {
        if (enemyData.type == Enemies.AttackType.Beamed)
        {
            for (int i = 0; i < enemyData.splitAmount; i++)
            {
                if (i == 0)
                {
                    Instantiate(enemyToSpawn, transform.position, Quaternion.identity);
                }
                if (i == 1)
                {
                    Instantiate(enemyToSpawn, transform.position + offset, Quaternion.identity);
                }
                if (i == 2)
                {
                    Instantiate(enemyToSpawn, transform.position + offset2, Quaternion.identity);
                }
            }
        }
    }
    void Start()
    {
        health = enemyData.health;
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
        Look();
        rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, enemyData.maxSpeed);
        Metronome();
        float playerDistance = Vector2.Distance(rb.position, player.gameObject.transform.position);
        Following();
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
    public void Look()
    {
        Vector3 look = transform.InverseTransformPoint(target.transform.position);
        float angle = Mathf.Atan2(look.y, look.x) * Mathf.Rad2Deg - 90;

        transform.Rotate(0, 0, angle);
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

        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, direction * enemyData.speed, Time.deltaTime * enemyData.slerp);

        float distance = Vector2.Distance(rb.position, path.vectorPath[currentWaypoint]);

        float targetDistance = Vector2.Distance(rb.position, player.gameObject.transform.position);

        if (distance < nextWaypointDistance)
        {
            currentWaypoint++;
        }
    }

    public void Hurt()
    {
        hurt.Play();
    }
    public void Attack()
    {
        float targetDistance = Vector2.Distance(rb.position, player.gameObject.transform.position);
        if (targetDistance <= enemyData.distanceToAttack && isAttacking == true)
        {
            if (!enemyData.isRanged)
            {
                attack.Play();
                rb.linearVelocity = Vector2.zero;
                GameObject currentHitbox = hitboxes[0];
                currentHitbox.SetActive(true);
                if (enemyData.type != Enemies.AttackType.Whole)
                StartCoroutine(AttackBuffer(currentHitbox));
            }
            else
            {
                attack.Play();
                rb.linearVelocity = Vector2.zero;
            }
        }
    }

    public IEnumerator AttackBuffer(GameObject hitbox)
    {
        yield return new WaitForSeconds(enemyData.hitboxHeldTime);
        Statics.Move(hitboxes, hitboxes.IndexOf(hitboxes[0]), hitboxes.IndexOf(hitboxes.Last()));
        hitbox.SetActive(false);
        isAttacking = false;
    }

    public void ChangeBPM(float change)
    {
        bpm = change;
        bpm = 60 / bpm;
    }
    public void Metronome()
    {
        metronome += Time.deltaTime;

        if (metronome >= beatInterval)
        {
            if (enemyData.type == Enemies.AttackType.Whole || enemyData.type == Enemies.AttackType.Rest)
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
                    hitboxes[0].SetActive(false);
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
