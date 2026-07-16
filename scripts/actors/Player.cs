using Godot;
using System;

public partial class Player : CharacterBody2D
{
	[Export] private float _speed = 300.0f;
	[Export] private float _friction = 1200.0f;
	[Export] private float _acceleration = 200.0f;
	[Export] private float _jumpVelocity = -400.0f;
	[Export] private int _maxJump = 2;
	private int _jumpCount = 0;

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}
		else
		{
			_jumpCount = 0;
		}

		// Handle Jump.
		if (Input.IsActionJustPressed("ui_accept") && _jumpCount < _maxJump)
		{
			velocity.Y = _jumpVelocity;
			_jumpCount++;
		}

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		if (direction != Vector2.Zero)
		{
			velocity.X = Mathf.MoveToward(Velocity.X, direction.X * _speed, _acceleration * (float)delta);
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, _friction * (float)delta);
		}

		Velocity = velocity;
		MoveAndSlide();
	}
}
