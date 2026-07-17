using Godot;
using System;

public partial class Player : CharacterBody2D
{
	[ExportGroup("Movimento")]
	[Export] private float _speed = 300.0f;
	[Export] private float _friction = 1200.0f;
	[Export] private float _acceleration = 200.0f;
	
	[ExportGroup("Dash")]
	[Export] private float _dashSpeed = 600.0f;
	[Export] private float _dashTime = 0.2f;
	private float _dashDir = 0.0f;
	private bool _isDashing = false;
	
	[ExportGroup("Pulo")]
	[Export] private float _jumpVelocity = -400.0f;
	[Export] private int _maxJump = 2;
	private int _jumpCount = 0;
	private bool _isJumping = false;
	
	private Vector2 _velocity = Vector2.Zero;
	private Timer _dashTimer;

	public override void _Ready()
	{
		_dashTimer = GetNode<Timer>("DashTimer");
		_dashTimer.Timeout += OnDashTimerOut;
	}

	public override void _PhysicsProcess(double delta)
	{
		 _velocity = Velocity;

		HandleGravity(delta);

		// Handle Jump.
		if (Input.IsActionJustPressed("ui_accept") && _jumpCount < _maxJump && !_isDashing)
		{
			HandleJump();
		}
		else if (Input.IsActionJustPressed("dash") && !IsOnFloor() && !_isDashing && _isJumping)
		{
			HandleDash();
		}

		HandleMove(delta);

		Velocity = _velocity;
		MoveAndSlide();
	}

	private void HandleJump()
	{
		_velocity.Y = _jumpVelocity;
		_jumpCount++;
		_isJumping = true;
	}

	private void HandleGravity(double delta)
	{
		// Add the gravity.
		if (!IsOnFloor() && !_isDashing)
		{
			_velocity += GetGravity() * (float)delta;
		}
		else
		{
			_jumpCount = 0;
			_isJumping = false;
		}
	}

	private void HandleMove(double delta)
	{
		if (_isDashing)
		{
			_velocity.X = _dashDir * _dashSpeed;
		}
		else
		{
			//Get the input direction and handle the movement/deceleration.
			// As good practice, you should replace UI actions with custom gameplay actions.
			Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
			if (direction != Vector2.Zero)
			{
				_velocity.X = Mathf.MoveToward(Velocity.X, direction.X * _speed, _acceleration * (float)delta);
			}
			else
			{
				_velocity.X = Mathf.MoveToward(Velocity.X, 0, _friction * (float)delta);
			}
		}
	}

	private void HandleDash()
	{
		_isDashing = true;
		_dashTimer.Start(_dashTime);
		
		Vector2 dir = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		_dashDir = dir.X != 0 ? dir.X : 1.0f;
		
		_velocity.Y = 0;
	}

	private void OnDashTimerOut()
	{
		_isDashing = false;
	}
}
