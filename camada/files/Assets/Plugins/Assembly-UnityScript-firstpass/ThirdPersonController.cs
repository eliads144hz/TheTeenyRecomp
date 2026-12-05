using System;
using UnityEngine;

[Serializable]
public class ThirdPersonController : MonoBehaviour
{
	public AnimationClip idleAnimation;

	public AnimationClip walkAnimation;

	public AnimationClip runAnimation;

	public AnimationClip jumpPoseAnimation;

	public float walkMaxAnimationSpeed;

	public float trotMaxAnimationSpeed;

	public float runMaxAnimationSpeed;

	public float jumpAnimationSpeed;

	public float landAnimationSpeed;

	private Animation _animation;

	private CharacterState _characterState;

	public float walkSpeed;

	public float trotSpeed;

	public float runSpeed;

	public float inAirControlAcceleration;

	public float jumpHeight;

	public float gravity;

	public float speedSmoothing;

	public float rotateSpeed;

	public float trotAfterSeconds;

	public bool canJump;

	private float jumpRepeatTime;

	private float jumpTimeout;

	private float groundedTimeout;

	private float lockCameraTimer;

	private Vector3 moveDirection;

	private float verticalSpeed;

	private float moveSpeed;

	private CollisionFlags collisionFlags;

	private bool jumping;

	private bool jumpingReachedApex;

	private bool movingBack;

	private bool isMoving;

	private float walkTimeStart;

	private float lastJumpButtonTime;

	private float lastJumpTime;

	private float lastJumpStartHeight;

	private Vector3 inAirVelocity;

	private float lastGroundedTime;

	private bool isControllable;

	public virtual void Awake()
	{
	}

	public virtual void UpdateSmoothedMovementDirection()
	{
	}

	public virtual void ApplyJumping()
	{
	}

	public virtual void ApplyGravity()
	{
	}

	public virtual float CalculateJumpVerticalSpeed(float targetJumpHeight)
	{
		return 0f;
	}

	public virtual void DidJump()
	{
	}

	public virtual void Update()
	{
	}

	public virtual void OnControllerColliderHit(ControllerColliderHit hit)
	{
	}

	public virtual float GetSpeed()
	{
		return 0f;
	}

	public virtual bool IsJumping()
	{
		return false;
	}

	public virtual bool IsGrounded()
	{
		return false;
	}

	public virtual Vector3 GetDirection()
	{
		return default(Vector3);
	}

	public virtual bool IsMovingBackwards()
	{
		return false;
	}

	public virtual float GetLockCameraTimer()
	{
		return 0f;
	}

	public virtual bool IsMoving()
	{
		return false;
	}

	public virtual bool HasJumpReachedApex()
	{
		return false;
	}

	public virtual bool IsGroundedWithTimeout()
	{
		return false;
	}

	public virtual void Reset()
	{
	}

	public virtual void Main()
	{
	}
}
