using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class CharacterMotor : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024SubtractNewPlatformVelocity_00243 : GenericGenerator<object>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			internal Transform _0024platform_00244;

			internal CharacterMotor _0024self__00245;

			public _0024(CharacterMotor self_)
			{
			}

			public override bool MoveNext()
			{
				return false;
			}
		}

		internal CharacterMotor _0024self__00246;

		public _0024SubtractNewPlatformVelocity_00243(CharacterMotor self_)
		{
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return null;
		}
	}

	public bool canControl;

	public bool useFixedUpdate;

	[NonSerialized]
	public Vector3 inputMoveDirection;

	[NonSerialized]
	public bool inputJump;

	public CharacterMotorMovement movement;

	public CharacterMotorJumping jumping;

	public CharacterMotorMovingPlatform movingPlatform;

	public CharacterMotorSliding sliding;

	[NonSerialized]
	public bool grounded;

	[NonSerialized]
	public Vector3 groundNormal;

	private Vector3 lastGroundNormal;

	private Transform tr;

	private CharacterController controller;

	public virtual void Awake()
	{
	}

	private void UpdateFunction()
	{
	}

	public virtual void FixedUpdate()
	{
	}

	public virtual void Update()
	{
	}

	private Vector3 ApplyInputVelocityChange(Vector3 velocity)
	{
		return default(Vector3);
	}

	private Vector3 ApplyGravityAndJumping(Vector3 velocity)
	{
		return default(Vector3);
	}

	public virtual void OnControllerColliderHit(ControllerColliderHit hit)
	{
	}

	private IEnumerator SubtractNewPlatformVelocity()
	{
		return null;
	}

	private bool MoveWithPlatform()
	{
		return false;
	}

	private Vector3 GetDesiredHorizontalVelocity()
	{
		return default(Vector3);
	}

	private Vector3 AdjustGroundVelocityToNormal(Vector3 hVelocity, Vector3 groundNormal)
	{
		return default(Vector3);
	}

	private bool IsGroundedTest()
	{
		return false;
	}

	public virtual float GetMaxAcceleration(bool grounded)
	{
		return 0f;
	}

	public virtual float CalculateJumpVerticalSpeed(float targetJumpHeight)
	{
		return 0f;
	}

	public virtual bool IsJumping()
	{
		return false;
	}

	public virtual bool IsSliding()
	{
		return false;
	}

	public virtual bool IsTouchingCeiling()
	{
		return false;
	}

	public virtual bool IsGrounded()
	{
		return false;
	}

	public virtual bool TooSteep()
	{
		return false;
	}

	public virtual Vector3 GetDirection()
	{
		return default(Vector3);
	}

	public virtual void SetControllable(bool controllable)
	{
	}

	public virtual float MaxSpeedInDirection(Vector3 desiredMovementDirection)
	{
		return 0f;
	}

	public virtual void SetVelocity(Vector3 velocity)
	{
	}

	public virtual void Main()
	{
	}
}
