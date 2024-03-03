using System.Collections;
using FishNet.Object;
using FishNet.Connection;
using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class ThirdPersonController : NetworkBehaviour
{
    public PlayerStats stats;

    public Transform CenterOfPlayer;
    public MovementState CurrentMovementState { get; private set; } = MovementState.Idling;
    public Action<MovementState> OnMovementStateChange;

    private Rigidbody rb;
    private Camera playerCam;
    private Vector3 moveDirection = Vector3.zero;
    private bool isGrounded = true;
    private float turnSmoothTime = 0.1f;
    private float turnSmoothVelocity;
    private float moveSpeed;
    private Vector3 footOffset = new Vector3(0f,0.01f,0f);
    private float jumpCutMultiplier = 0.5f;

    private bool isHoldingSprint = false;

    private bool isWalking = false;
    private bool isSprinting = false;
    private bool isMantling = false;
    private bool isFalling = false;
    private bool isJumping = false;

    private Coroutine gravityCheckCo = null;
    private Coroutine speedingUpCo = null;

    public override void OnStartClient()
    {
        base.OnStartClient();

        if (base.IsOwner)
        {
            rb = this.GetComponent<Rigidbody>();
            playerCam = Camera.main;
            moveSpeed = stats.WalkSpeed;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            gameObject.GetComponent<ThirdPersonController>().enabled = false;
        }
    }

    public void GetDirectionInput(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;

        moveDirection.x = ctx.ReadValue<Vector2>().x;
        moveDirection.z = ctx.ReadValue<Vector2>().y;

    }

    public void Jump(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;

        if (ctx.started && isGrounded)
        {
            isJumping = true;
            rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
            rb.AddForce(Vector3.up * stats.JumpForce, ForceMode.Impulse);
        }
        else if (ctx.canceled && !isGrounded && rb.velocity.y > 0 && isJumping)
        {
            rb.AddForce(Vector2.down * rb.velocity.y * (1 - jumpCutMultiplier), ForceMode.Impulse);
        }
    }

    public void Sprint(InputAction.CallbackContext ctx)
    {
        if (!IsOwner) return;

        if (ctx.started)
        {
            isHoldingSprint = true;
            speedingUpCo = StartCoroutine(HandleSpeedUp());
        }

        if (ctx.canceled)
        {
            if (speedingUpCo != null)
            {
                StopCoroutine(speedingUpCo);
                speedingUpCo = null;
            }

            isHoldingSprint = false;
            moveSpeed = stats.WalkSpeed;
        }
    }

    private void Update()
    {
        if (!IsOwner) return;
        IsGroundedCheck();
        ChangeSpeedIfNotMoving();
        CheckIfJumpLanded();
        UpdateMovementState();
    }

    private void FixedUpdate()
    {
        if (!IsOwner) return;
        ProcessMovement();
        LimitSpeed();
        AdjustGravity();
        FallFaster();
    }

    private void ProcessMovement()
    {
        bool canMantle = false;
        Vector3 direction = moveDirection.normalized;
        bool thereIsInput = direction.magnitude >= 0.1f;

        canMantle = CheckIfCanMantle(thereIsInput, out RaycastHit hit);

        if (thereIsInput)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + playerCam.transform.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
            rb.MoveRotation(Quaternion.Euler(new Vector3(0f, angle, 0f)));

            Vector3 updatedDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

            updatedDirection = CheckSlope(updatedDirection);

            if (canMantle && Vector3.Dot(hit.normal, Vector3.up) == 0)
            {
                rb.AddForce(Vector3.up * 20f, ForceMode.Force);
                this.isMantling = true;
                this.isWalking = false;
                this.isSprinting = false;
            }
            else
            {
                rb.AddForce(updatedDirection.normalized * moveSpeed, ForceMode.Force);
                this.isWalking = true;
                this.isMantling = false;
                this.isSprinting = false;
            }
        }
        else
        {
            isWalking = false;
            isMantling = false;
            isSprinting = false;
        }
    }

    private bool CheckIfCanMantle(bool thereIsInput, out RaycastHit raycastHit)
    {
        bool middleBodyIsClear = !Physics.Raycast(CenterOfPlayer.position, transform.forward, 1f);
        bool toesHittingWall = Physics.Raycast(transform.position + footOffset, transform.forward, out RaycastHit hit, 1f);
        raycastHit = hit;
        return middleBodyIsClear && toesHittingWall && isGrounded == false && thereIsInput;
    }

    private Vector3 CheckSlope(Vector3 direction)
    {
        Ray ray = new Ray(transform.position + Vector3.up * 0.025f, Vector3.down);
        if (Physics.Raycast(ray, out RaycastHit hit, 0.3f))
        {
            return Vector3.ProjectOnPlane(direction, hit.normal).normalized * direction.magnitude;
        }
        else
        {
            return direction;
        }
    }

    private void IsGroundedCheck()
    {
        Ray ray = new Ray(transform.position + Vector3.up * 0.025f, Vector3.down);
        if (Physics.Raycast(ray, out RaycastHit hit, 0.2f))
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }
    }

    private void LimitSpeed()
    {
        Vector3 flatVel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

        if (flatVel.magnitude > 15f)
        {
            Vector3 limitedVel = flatVel.normalized * 15f;
            rb.velocity = new Vector3(limitedVel.x, rb.velocity.y, limitedVel.z);
        }
    }

    private void FallFaster()
    {
        if (!isGrounded && rb.velocity.y <= 0f)
        {
            rb.AddForce(Physics.gravity * 2, ForceMode.Force);
            isFalling = true;
        }
        else
        {
            isFalling = false;
        }
    }

    private void AdjustGravity()
    {
        var isFloating = isGrounded && gravityCheckCo == null && rb.useGravity == false && !Physics.Raycast(transform.position, Vector3.down, 0.1f);

        if (isGrounded && gravityCheckCo == null && rb.useGravity == true)
        {
            gravityCheckCo = StartCoroutine(RemoveGravity());
        }
        else if (isGrounded == false && rb.useGravity == false)
        {
            rb.useGravity = true;
        }

        if (isFloating && moveDirection == Vector3.zero)
        {
            rb.AddForce(Physics.gravity * 2, ForceMode.Force);
        }
    }

    private IEnumerator HandleSpeedUp()
    {
        moveSpeed = stats.SprintSpeed * 0.8f;

        while (moveSpeed < stats.SprintSpeed)
        {
            moveSpeed += stats.Acceleration * Time.deltaTime;
            if (moveSpeed > stats.SprintSpeed)
            {
                moveSpeed = stats.SprintSpeed;
            }

            yield return null;
        }

        speedingUpCo = null;
    }

    private void CheckIfJumpLanded()
    {
        if (isJumping && rb.velocity.y < 0 && isGrounded)
        {
            isJumping = false;
        }

        Debug.Log(isJumping);
    }

    private void ChangeSpeedIfNotMoving()
    {
        bool noMovementInput = moveDirection.magnitude <= 0.1f;
        bool thereIsMovementInput = moveDirection.magnitude > 0.1f;

        if (noMovementInput)
        {
            moveSpeed = stats.WalkSpeed;
            isSprinting = false;
            isWalking = false;
        }
        else if (thereIsMovementInput && isHoldingSprint && speedingUpCo == null)
        {
            speedingUpCo = StartCoroutine(HandleSpeedUp());
            isSprinting = true;
        }
        else if (isHoldingSprint)
        {
            isSprinting = true;
        }
    }

    private IEnumerator RemoveGravity()
    {
        yield return new WaitForSeconds(0.5f);
        rb.useGravity = false;
        gravityCheckCo = null;
    }

    private void UpdateMovementState()
    {
        if (isMantling)
        {
            ChangeState(MovementState.Mantling);
        }
        else if(isFalling)
        {
            ChangeState(MovementState.Falling);
        }
        else if (isSprinting)
        {
            ChangeState(MovementState.Sprinting);
        }
        else if(isWalking){
            ChangeState(MovementState.Walking);
        }
        else
        {
            ChangeState(MovementState.Idling);
        }
    }

    private void ChangeState(MovementState movementState)
    {
        if (this.CurrentMovementState == movementState) return;

        switch (movementState)
        {
            case MovementState.Walking:
                this.CurrentMovementState = MovementState.Walking;
                break;
            case MovementState.Sprinting:
                this.CurrentMovementState = MovementState.Sprinting;
                break;
            case MovementState.Mantling:
                this.CurrentMovementState = MovementState.Mantling;
                break;
            case MovementState.Falling:
                this.CurrentMovementState = MovementState.Falling;
                break;
            default:
                this.CurrentMovementState = MovementState.Idling;
                break;
        }

        OnMovementStateChange?.Invoke(CurrentMovementState);
    }
}
public enum MovementState
{
    Idling,
    Walking,
    Sprinting,
    Mantling,
    Falling
}
