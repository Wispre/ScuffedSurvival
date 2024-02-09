using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Player/Stats")]
public class PlayerStats: ScriptableObject
{
    public float WalkSpeed;
    public float SprintSpeed;
    public float MaxSlopeAngle;
    public float JumpForce;
    public float MaxSpeed;
}
