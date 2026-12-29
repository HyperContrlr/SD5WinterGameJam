using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.ParticleSystem;
using static UnityEngine.Rendering.DebugUI;

public class EnemyController : MonoBehaviour
{
    [SerializeField] public Transform target;
    [SerializeField] public List<Transform> firePoints;
    [SerializeField] public Enemies enemyData;
    [SerializeField] public float nextWaypointDistance = 3f;
    [SerializeField] public float bpm, beatInterval, metronome, health, targetDistance;
    [SerializeField] public AudioSource hurt, attack, move;
    [SerializeField] public int currentBeat, laserCount;
    [SerializeField] public List<GameObject> hitboxes;
    private Path path;

    private int currentWaypoint = 0;

    private bool reachedEndOfPath = false;

    private RaycastHit2D hit, hit2;

    [SerializeField] LayerMask enemy;
    public Seeker seeker;
    private Rigidbody2D rb;
    private GameObject tempObject;

    [SerializeField] public Bullet bulletType;
    [SerializeField] public bool isAttacking, isLaser, canShoot;

    [SerializeField] public List<LineRenderer> lasers;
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
        canShoot = true;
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
    public void OnDrawGizmos()
    {
      
    }

    private void FixedUpdate()
    {
      
    }
    void Update()
    {
        targetDistance = Vector2.Distance(rb.position, player.gameObject.transform.position);
        Look();
        rb.linearVelocity = Vector2.ClampMagnitude(rb.linearVelocity, enemyData.maxSpeed);
        Metronome();
        Following();
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
    public void Look()
    {
        if (!isLaser)
        {
            Vector3 look = transform.InverseTransformPoint(target.transform.position);
            float angle = Mathf.Atan2(look.y, look.x) * Mathf.Rad2Deg - 90;

            transform.Rotate(0, 0, angle);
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
        if (enemyData.isRanged && targetDistance <= enemyData.distanceToAttack)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        else
        {
            Vector2 direction = ((Vector2)path.vectorPath[currentWaypoint] - rb.position).normalized;

            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, direction * enemyData.speed, Time.deltaTime * enemyData.slerp);

            float distance = Vector2.Distance(rb.position, path.vectorPath[currentWaypoint]);

            if (distance < nextWaypointDistance)
            {
                currentWaypoint++;
            }
        }
    }

    public void Hurt()
    {
        hurt.Play();
    }
    public void Attack()
    {
        if (targetDistance <= enemyData.distanceToAttack && isAttacking)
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
                if (enemyData.type == Enemies.AttackType.Beamed)
                {
                    if (enemyData.type == Enemies.AttackType.Beamed && isAttacking && canShoot && !isLaser)
                    {
                        rb.linearVelocity = Vector2.zero;
                        isLaser = true;
                        if (laserCount == 1)
                        {
                            StartCoroutine(ShootLaser(lasers[0], firePoints[0]));   
                        }
                        if (laserCount > 1)
                        {
                            
                            StartCoroutine(ShootMultipleLasers(lasers, firePoints));
                        }
                    }
                }
                else
                {
                    rb.linearVelocity = Vector2.zero;
                    Shoot();
                }
            }
        }
    }

    public void Shoot()
    {
        if (canShoot == true)
        {
            attack.Play();
            Instantiate(bulletType.bulletPattern, firePoints[0].position, firePoints[0].rotation);
            isAttacking = false;
            canShoot = false;
            StartCoroutine(RangedAttackBuffer());
        }
    }

    public IEnumerator ShootLaser(LineRenderer laser, Transform fire)
    {
        Vector2 direction = fire.transform.up;
        RaycastHit2D hit = Physics2D.Raycast(fire.position, direction, Mathf.Infinity, enemy);
        Vector2 endPoint = new Vector2();
        if (hit.collider != null)
        {
            endPoint = hit.point;
            Debug.Log($"Hit: + {hit.collider.name}");
        }
        else
        {
            endPoint = transform.position + (transform.up.normalized * 1000);
        }
        laser.SetPosition(0, fire.position);
        laser.SetPosition(1, endPoint);
        laser.gameObject.SetActive(true);

        yield return new WaitForSeconds(enemyData.hitboxHeldTime);
        laser.gameObject.SetActive(false);

        yield return new WaitForSeconds(enemyData.laserCooldown);
        isLaser = false;
        isAttacking = false;
        canShoot = true;
    }
    public IEnumerator ShootMultipleLasers(List<LineRenderer> lasers, List<Transform> fires)
    {
        int i = 0;
        foreach (var laser in lasers)
        {
            Vector2 direction = fires[i].transform.up;
            RaycastHit2D hit = Physics2D.Raycast(fires[i].position, direction, Mathf.Infinity, enemy);
            
            Vector2 endPoint = new Vector2();
            if (hit.collider != null)
            {
                endPoint = hit.point;
                Debug.Log($"Hit: + {hit.collider.name}");
            }
            else
            {
                endPoint = transform.position + (transform.up.normalized * 1000);
            }
            laser.SetPosition(0, fires[i].position);
            laser.SetPosition(1, endPoint);
            laser.gameObject.SetActive(true);
            i++;
        }
        yield return new WaitForSeconds(enemyData.hitboxHeldTime);
        foreach (var laser in lasers)
        laser.gameObject.SetActive(false);

        yield return new WaitForSeconds(enemyData.laserCooldown);
        isLaser = false;
        isAttacking = false;
        canShoot = true;
    }
    public IEnumerator AttackBuffer(GameObject hitbox)
    {
        yield return new WaitForSeconds(enemyData.hitboxHeldTime);
        Statics.Move(hitboxes, hitboxes.IndexOf(hitboxes[0]), hitboxes.IndexOf(hitboxes.Last()));
        hitbox.SetActive(false);
        isAttacking = false;
    }
    public IEnumerator RangedAttackBuffer()
    {
        yield return new WaitForSeconds(enemyData.hitboxHeldTime);
        canShoot = true;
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
