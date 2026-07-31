using Godot;
using System;

public partial class PlayerCamera : Camera2D
{
	public void Shake(float intensity = 6.0f, float duration = 0.2f)
    {
        Tween tween = CreateTween();
        int steps = 5;
        float stepDuration = duration / steps;

        for (int i = 0; i < steps; i++)
        {
            Vector2 randomOffset = new Vector2(
                (float)GD.RandRange(-intensity, intensity),
                (float)GD.RandRange(-intensity, intensity)
            );
            tween.TweenProperty(this, "offset", randomOffset, stepDuration);
        }

        tween.TweenProperty(this, "offset", Vector2.Zero, stepDuration);
	}
}
