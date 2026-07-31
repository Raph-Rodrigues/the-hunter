using Godot;

public partial class Player : CharacterBody2D
{
    [Signal]
    public delegate void AmmoChangedEventHandler(int currentAmmo, int maxAmmo);

    [ExportGroup("Movimento")]
	[Export] private float _speed = 300.0f;
	[Export] private float _friction = 1200.0f;
	[Export] private float _acceleration = 200.0f;

	[ExportGroup("Dash")]
	[Export] private float _dashSpeed = 600.0f;
	[Export] private float _dashTime = 0.2f;

	[ExportGroup("Pulo")]
	[Export] private float _jumpVelocity = -400.0f;
	[Export] private int _maxJump = 2;

	[ExportSubgroup("Pulo na Parede e Deslizamento na parede")]
	[Export] private float _wallSlideSpeed = 100.0f;
	[Export] private float _wallJumpDir = 400.0f;
	[Export] private float _wallJumpVelY = -350.0f;
    [Export] private float _slideTime = 2.5f;

    [ExportGroup("Combate")]
    [Export] private int _maxAmmo = 4;
    [Export] private PackedScene _projectileScene;

    [ExportGroup("Sistema de Vida")]
    [Export] private int _maxHealth = 2;
    [Export] private HeartFollower _heartCompanion;
    [Export] private PlayerCamera _camera;

	private Vector2 _velocity = Vector2.Zero;
    private Vector2 _aimDir = Vector2.Right;
    private Vector2 _knockbackVel = Vector2.Zero;

	private Timer _dashTimer;
	private Timer _slideTimer;
    private Marker2D _aimPivot;

	private int _jumpCount;
    private int _currentAmmo;
    private int _currentHealth;
    private float _dashDir;

	private bool _isDashing;
	private bool _isJumping;
	private bool _isSliding;
    private bool _canSlide;
    private bool _isAmming;
    private bool _isKnockback;

	public override void _Ready()
	{
		_isJumping = false;
		_isDashing = false;
		_isSliding = false;
        _canSlide = true;
        _isKnockback = false;

        _currentHealth = _maxHealth;
        if (_heartCompanion != null)
        {
            _heartCompanion.SetTarget(this);
        }

        _currentAmmo = _maxAmmo;
        EmitSignal(SignalName.AmmoChanged, _currentAmmo, _maxAmmo);

		_dashTimer = GetNode<Timer>("DashTimer");
		_dashTimer.Timeout += OnDashTimerOut;

		_slideTimer = GetNode<Timer>("SlideTimer");
        _slideTimer.Timeout += OnSlideTimeOut;

        _aimPivot = GetNode<Marker2D>("AimPivot");
        _aimPivot.Visible = false;
	}

    public override void _PhysicsProcess(double delta)
    {
        _velocity = Velocity;

        if (_isKnockback)
        {
            HandleKcnockback(delta);
            return;
        }

        HandleGravity(delta);

        // Aiming and Shooting Handler
        HandleCombat();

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

    private void HandleKcnockback(double delta)
    {
        _velocity.X = Mathf.MoveToward(_velocity.X, 0, 800.0f * (float)delta);
        _velocity.Y += GetGravity().Y * (float)delta;
        Velocity = _velocity;
        MoveAndSlide();
    }

    private void HandleCombat()
    {
        _isAmming = Input.IsActionPressed("aim");

        if (_isAmming) // Aiming
        {
            _aimPivot.Visible = true;

            // direction aim
            Vector2 mousePos = GetGlobalMousePosition();
            float dirX = mousePos.X > GlobalPosition.X ? 1.0f : -1.0f;

            Vector2 rawDirToMouse = (mousePos - GlobalPosition).Normalized();

            float angle = 0f;
            if (rawDirToMouse.Y < -0.3f) // up
            {
                angle = -Mathf.Pi / 4;
            }
            else if (rawDirToMouse.Y > 0.3f) // down
            {
                angle = Mathf.Pi / 4;
            }
            else // foward
            {
                angle = 0;
            }

            // setting the aim angle and direction on the UI Label
            float finalAngle = dirX > 0 ? angle : -angle;
            _aimDir = new Vector2(dirX, 0).Rotated(finalAngle).Normalized();

            _aimPivot.Rotation = _aimDir.Angle();

            // handle shoot
            if (Input.IsActionJustPressed("shoot") && _currentAmmo > 0)
            {
                Shoot();
            }
        }
        else
        {
            _aimPivot.Visible = false;
        }

        // handle reload
        if (Input.IsActionJustPressed("reload"))
        {
            _currentAmmo = _maxAmmo;
            EmitSignal(SignalName.AmmoChanged, _currentAmmo, _maxAmmo);
            GD.Print("Arma recarregada!");
        }
    }

    private void Shoot()
    {
        _currentAmmo--;
        EmitSignal(SignalName.AmmoChanged, _currentAmmo, _maxAmmo); // handle HUD
        GD.Print($"Tiro disparado! munição restante: {_currentAmmo}");

        if (_projectileScene != null) // instantiate the object on the scene
        {
            Bullet bullet = _projectileScene.Instantiate<Bullet>();

            GetParent().AddChild(bullet);

            bullet.GlobalPosition = GlobalPosition + (_aimDir * 25.0f);
            bullet.SetDirection(_aimDir);
        }
    }

	private void HandleJump()
	{
		if (IsOnWall() && !IsOnFloor())
		{
			HandleWallJump();
		}
		else if (_jumpCount < _maxJump)
		{
			_velocity.Y = _jumpVelocity;
			_jumpCount++;
			_isJumping = true;
		}
	}

	private void HandleWallJump()
	{
		_isSliding = false;
		float wallNormalX = GetWallNormal().X;

		_velocity.Y = _wallJumpVelY;
		_velocity.X = wallNormalX * _wallJumpDir;

		_jumpCount = 1;
		_isJumping = true;
	}

	private void HandleWallSlide()
	{
		if (IsOnWall() && !IsOnFloor() && _velocity.Y > 0)
		{
			if (_canSlide && !_isSliding)
			{
				_isSliding = true;
				_slideTimer.Start(_slideTime);
			}

			if (_isSliding)
			{
				_velocity.Y = Mathf.Min(_velocity.Y, _wallSlideSpeed);
			}
		}
		else if (!IsOnWall())
		{
			_isSliding = false;
			_canSlide = true;
			_slideTimer.Stop();
		}
	}

	private void HandleGravity(double delta)
	{
		// Add the gravity.
		if (!IsOnFloor() && !_isDashing)
		{
			_velocity += GetGravity() * (float)delta;
			HandleWallSlide();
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
				_velocity.X = Mathf.MoveToward(_velocity.X, direction.X * _speed, _acceleration * (float)delta);
			}
			else
			{
				_velocity.X = Mathf.MoveToward(_velocity.X, 0, _friction * (float)delta);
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

    public void TakeDamage(int damage, Vector2 knockbackImpulse)
    {
        if (_isKnockback || _currentHealth <= 0) return;

        _currentHealth -= damage;
        GD.Print($"Player tomou dano! Vida restante: {_currentHealth}");

        if (_camera != null)
        {
            _camera.Shake(intensity: 7.0f, duration: 0.25f);
        }

        if (_currentHealth == 1 && _heartCompanion != null)
        {
            _heartCompanion.LoseLifeAnimation();
            _heartCompanion = null;
        }

        ApplyKnockback(knockbackImpulse);
        if (_currentHealth <= 0)
        {
            DieInstant();
        }
    }

    public void DieInstant()
    {
        GD.Print("Player MORREU!");
        GetTree().CallDeferred(SceneTree.MethodName.ReloadCurrentScene);
    }

    private async void ApplyKnockback(Vector2 impulse)
    {
        _isKnockback = true;
        _velocity = impulse;
        Velocity = _velocity;

        await ToSignal(GetTree().CreateTimer(0.2f), SceneTreeTimer.SignalName.Timeout);

        _isKnockback = false;
    }

	private void OnDashTimerOut()
	{
		_isDashing = false;
	}

	private void OnSlideTimeOut()
	{
		_isSliding = false;
		_canSlide = false;
	}
}
