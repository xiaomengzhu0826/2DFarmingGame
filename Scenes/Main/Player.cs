using Godot;
using System;

public partial class Player : CharacterBody2D
{
	private float _moveSpeed = 100f;
	private Vector2 _facingDirection;

	private AnimatedSprite2D _animatedSprite2D;

	public override void _Ready()
	{
		_facingDirection = Vector2.Down;
		_animatedSprite2D = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
	}

	public override void _PhysicsProcess(double delta)
	{
		var moveInput = Input.GetVector("p1_left", "p1_right", "p1_up", "p1_down");

		if (moveInput != Vector2.Zero)
		{
			_facingDirection = moveInput;
		}

		Velocity = moveInput * _moveSpeed;
		MoveAndSlide();
		Animation();
	}

	private void Animation()
	{
		string state = Velocity.Length() > 0 ? "walk" : "idle";
		string direction = string.Empty;

		if (Mathf.Abs(_facingDirection.X) > Mathf.Abs(_facingDirection.Y))
		{
			if (_facingDirection.X > 0)
			{
				direction = "right";
			}
			else
			{
				direction = "left";
			}
		}
		else
		{
			if (_facingDirection.Y > 0)
			{
				direction = "down";
			}
			else
			{
				direction = "up";
			}
		}

		string aninName = state + "_" + direction;
		_animatedSprite2D.Play(aninName);

	}
}
