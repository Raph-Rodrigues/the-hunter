using Godot;

public partial class Bullet : Area2D
{
    [Export] private float _speed = 800.0f;
    private Vector2 _dir = Vector2.Zero;

    public void SetDirection(Vector2 direction)
    {
        _dir = direction.Normalized();
        Rotation = _dir.Angle();
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        Position += _dir * _speed * (float)delta;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player)
        {
            return;
        }
        QueueFree();
    }

    private void OnBulletNotifierScreenExited()
    {
        QueueFree();
    }
}
