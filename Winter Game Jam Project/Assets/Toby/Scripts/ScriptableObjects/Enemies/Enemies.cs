using UnityEngine;

[CreateAssetMenu(fileName = "Enemies", menuName = "Scriptable Objects/Enemies")]
public class Enemies : ScriptableObject
{
    public enum AttackType
    {
        Quarter,
        Eighth,
        Whole,
        Half,
        Sixteenth,
        Rest,
        Beamed
    }
    [SerializeField] public float speed, distanceToAttack, health, maxSpeed, hitboxHeldTime, slerp, laserCooldown;
    [SerializeField] public int maxBeats, beatIncrease, splitAmount;
    [SerializeField] public bool isRanged;

    [SerializeField] public AttackType type;
}
