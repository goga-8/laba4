using Godot;
using System;

/// Интерфейс для всех объектов, способных получать урон и умирать
public interface IDamageable {
	/// Вызывается при получении урона
	public abstract void TakeDamage(int damage);

	/// Вызывается при смерти
	public abstract void Die();
}
