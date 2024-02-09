using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonController : MonoBehaviour
{
    public PlayerStats stats;

    private Rigidbody rb;
    private Camera playerCam;
    private Vector3 moveDirection = Vector3.zero;
    private bool isGrounded = true;
    private float turnSmoothTime = 0.1f;
    private float turnSmoothVelocity;

    public void GetDirectionInput(InputAction.CallbackContext ctx)
    {
        moveDirection.x = ctx.ReadValue<Vector2>().x;
        moveDirection.z = ctx.ReadValue<Vector2>().y;
    }

    public void Jump(InputAction.CallbackContext ctx)
    {
        if(ctx.started && isGrounded)
        {
            rb.AddForce(Vector3.up * stats.JumpForce, ForceMode.Impulse);
        }
    }

    private void ProcessMovement()
    {
        Vector3 direction = moveDirection.normalized;

        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + playerCam.transform.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            rb.MoveRotation(Quaternion.Euler(new Vector3(0f,angle,0f)));

            Vector3 updatedDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            rb.AddForce(updatedDirection.normalized * stats.WalkSpeed, ForceMode.VelocityChange);
        }
    }


    private void Awake()
    {
        rb = this.GetComponent<Rigidbody>();
        playerCam = Camera.main;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        IsGroundedCheck();
    }

    private void FixedUpdate()
    {
        ProcessMovement();
    }
    private void IsGroundedCheck()
    {
        Ray ray = new Ray(this.transform.position + Vector3.up * 0.025f, Vector3.down);
        if (Physics.Raycast(ray, out RaycastHit hit, 0.3f))
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }
    }

    private void FallFaster()
    {
        if (isGrounded)
        {

        }
    }
}
