using Godot;
using System;

/// Тумба, имеющая 10 hp
public partial class Furniture : StaticBody3D, IDamageable
{
	/// Количество hp
	[Export]
	private int health = 10;

	/// Получить урон, если hp не больше 0, умереть
	public void TakeDamage(int damage)
	{
		health -= damage;
		if (health <= 0) 
			Die();
	}

	/// Выйти со сцены
	public void Die()
	{
		QueueFree();
	}
}
