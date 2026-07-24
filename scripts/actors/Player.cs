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
	private float _dashDir;
	private bool _isDashing;
	
	[ExportGroup("Pulo")]
	[Export] private float _jumpVelocity = -400.0f;
	[Export] private int _maxJump = 2;
	private int _jumpCount;
	private bool _isJumping;

	[ExportSubgroup("Pulo na Parede e Deslizamento na parede")]
	[Export] private float _wallSlideSpeed = 100.0f;
	[Export] private float _wallJumpDir = 400.0f;
	[Export] private float _wallJumpVelY = -350.0f;
	[Export] private float _slideTime = 2.5f;
	private Timer _slideTimer;
	private bool _isSliding;
	
	private Vector2 _velocity = Vector2.Zero;
	private Timer _dashTimer;

	public override void _Ready()
	{
		_isJumping = false;
		_isDashing = false;
		_isSliding = false;
		
		_dashTimer = GetNode<Timer>("DashTimer");
		_dashTimer.Timeout += OnDashTimerOut;
		
		_slideTimer = GetNode<Timer>("SlideTimer");
		_slideTimer.Timeout += OnSlideTimeOut;
	}

	public override void _PhysicsProcess(double delta)
	{
		 _velocity = Velocity;

		HandleGravity(delta);

		// Handle Jump.
		if (Input.IsActionJustPressed("ui_accept") && !_isDashing)
		{
			HandleJump();
		}
		// Handle Dash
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
		if (IsOnWall() && !IsOnFloor())
		{
			_isSliding = false;
			float wallNormalX = GetWallNormal().X;

			_velocity.Y = _wallJumpVelY;
			_velocity.X = wallNormalX * _wallJumpDir;

			_jumpCount = 1;
			_isJumping = true;
		}
		else if (_jumpCount < _maxJump)
		{
			_velocity.Y = _jumpVelocity;
			_jumpCount++;
			_isJumping = true;
		}
	}

	private void HandleGravity(double delta)
	{
		// Add the gravity.
		if (!IsOnFloor() && !_isDashing)
		{
			_velocity += GetGravity() * (float)delta;

			if (IsOnWall() && _velocity.Y > 0)
			{
				_velocity.Y = Mathf.Min(_velocity.Y, _wallSlideSpeed);
				_isSliding = true;
				_slideTimer.Start(_slideTime);
				if (_slideTime <= 0)
				{
					_slideTimer.Stop();
					_isSliding = false;
					_slideTime = 0;
					
					_velocity += GetGravity() * (float)delta;
				}
			}
		}
		else
		{
			_jumpCount = 0;
			_isJumping = false;
		}
	}

	private void HandleMove(double delta)
	{
		if (_isDashing && !_isSliding && !IsOnWall())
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

	private void OnSlideTimeOut()
	{
		_isSliding = false;
	}
}
