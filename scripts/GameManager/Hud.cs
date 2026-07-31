using Godot;
using System;

public partial class Hud : CanvasLayer
{
    [Export] private Label _ammoLabel;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        if (_ammoLabel == null)
        {
            _ammoLabel = GetNode<Label>("AmmoLabel");
        }
    }

	public void OnPlayerAmmoChanged(int currentAmmo, int maxAmmo)
    {
        if (_ammoLabel != null)
        {
            _ammoLabel.Text = $"Municção: {currentAmmo} / {maxAmmo}";
        }
	}

}
