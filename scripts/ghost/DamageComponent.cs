using Godot;
using System;

// Компонент, наносящий урон цели, получаемой от VisibilityCOmponent. Расчитывает, что цель - либо игрок, либо damageable. Если игрок - убивает и заканчивает игру
[GlobalClass]
public partial class DamageComponent : TargetComponent
{
	[Export]
	private float damageCooldown = 1;
	
	[Export]
	private int damage = 10;
	
	[Export]
	private float damageRadius = 1;
	
	public override void _Ready()
	{
		var t = new Timer() {
			OneShot = false,
			WaitTime = damageCooldown,
		};
		t.Timeout += dealDamage;
		
		AddChild(t);
		t.Start();
	}
	
	private void dealDamage() {
		if (Target is Player player && ((GetParent() as Node3D).GlobalPosition - player.GlobalPosition).Length() < damageRadius) {
			GetTree().Quit();
		} else if (Target != null && Target is IDamageable) {
			(Target as IDamageable).TakeDamage(damage);
		}
	}
}
