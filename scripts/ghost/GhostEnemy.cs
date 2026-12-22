using Godot;
using System;

// Враг-привидение. Вся логика реализована в копонентах
[GlobalClass]
public partial class GhostEnemy : CharacterBody3D, IDamageable
{
	public override void _Ready()
	{
	}

	public override void _Process(double delta)
	{
	}
	
	public void SetAlwaysVisible()
	{
		SetNoDepthTest(true);
	}

	public void SetHidden()
	{
		SetNoDepthTest(false);
	}

	private void SetNoDepthTest(bool enabled)
	{
		var meshInstance = GetNode<MeshInstance3D>("MeshInstance3D");
		
		if (meshInstance.GetActiveMaterial(0) is StandardMaterial3D material)
		{
			material.NoDepthTest = enabled;
		}
	}
	
	[Export]
	private float slowDownTime = 2.0f;
	
	[Export]
	private float slowDownFactor = 0.5f;
	
	// Замедляет на 2 секунды
	public async void TakeDamage(int damage) {
		var moveComponent = GetNodeOrNull<MoveComponent>("MoveComponent");
		if (moveComponent == null)
			return;

		float originalSpeed = moveComponent.Speed;
		moveComponent.Speed *= slowDownFactor;

		await ToSignal(GetTree().CreateTimer(slowDownTime), SceneTreeTimer.SignalName.Timeout);

		if (IsInstanceValid(moveComponent))
		{
			moveComponent.Speed = originalSpeed;
		}
	} 
	
	public void Die() {
		
	}
}
