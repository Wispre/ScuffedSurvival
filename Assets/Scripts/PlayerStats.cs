using UnityEngine;

[CreateAssetMenu(menuName = "Player/Stats")]
public class PlayerStats: ScriptableObject
{
    public float WalkSpeed;
    public float SprintSpeed;
    public float Acceleration;

    public float MaxSlopeAngle;
    public float JumpForce;

    public float MaxSpeed;
}
