using UnityEngine;

[CreateAssetMenu(fileName = "Bullet", menuName = "Scriptable Objects/Bullet")]
public class Bullet : ScriptableObject
{
    public int damage;
    public float bulletSpeed, lifeTime;

    public GameObject bulletPattern;
}
