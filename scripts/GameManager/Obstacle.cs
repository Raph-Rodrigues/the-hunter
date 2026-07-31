using Godot;
using System;

public partial class Obstacle : Area2D
{
    [Export] private int _damage = 1;
    [Export] private float _knockbackForce = 350.0f;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        BodyEntered += OnBodyEntered;
    }

	private void OnBodyEntered(Node2D body)
    {
        if (body is Player player)
        {
            Vector2 knockbackDir = (player.GlobalPosition - GlobalPosition).Normalized();

            knockbackDir.Y = -0.6f;
            knockbackDir = knockbackDir.Normalized();

            player.TakeDamage(_damage, knockbackDir * _knockbackForce);
        }
	}
}
