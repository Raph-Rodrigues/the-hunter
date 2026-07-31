using Godot;
using System;

public partial class HeartFollower : Node2D
{
    [Export] private Node2D _targetPlayer;
    [Export] private Vector2 _offset = new Vector2(-24.0f, -28.0f);
    [Export] private float _followSpeed = 6.0f;
    [Export] private float _amplitude = 6.0f;
    [Export] private float _speed = 5.0f;

    private float _time = 0;
    private bool _isLosingLife = false;

    public void SetTarget(Node2D target)
    {
        _targetPlayer = target;
        if (_targetPlayer != null)
        {
            GlobalPosition = _targetPlayer.GlobalPosition + _offset;
        }
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        if (_targetPlayer == null || _isLosingLife) return;

        _time += (float)delta * _speed;
        float sinOffsetY = Mathf.Sin(_time) * _amplitude;

        Vector2 targetPos = _targetPlayer.GlobalPosition + _offset + new Vector2(0, sinOffsetY);
        GlobalPosition = GlobalPosition.Lerp(targetPos, (float)delta * _followSpeed);
    }

    public void LoseLifeAnimation()
    {
        _isLosingLife = true;

        Tween tween = CreateTween().SetParallel(true);
        tween.TweenProperty(this, "scale", Vector2.Zero, 0.4f)
        .SetTrans(Tween.TransitionType.Back)
        .SetEase(Tween.EaseType.In);

        tween.TweenProperty(this, "modulate:a", 0.0f, 0.35f);

        tween.Chain().TweenCallback(Callable.From(QueueFree));
    }
}
