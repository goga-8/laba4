using Godot;
using System;

/// Дверь, которую можно закрывать и открывать при взаимодействии, она имеет 50 hp
[GlobalClass]
public partial class Door : Node3D, IDamageable, IInteractable
{
	/// Количество hp
	[Export]
	private int health = 50;

	/// Ссылка на animationPlayer для проигрывания анимаций закрытия и открытия
	[Export]
	private AnimationPlayer animationPlayer;

	/// Открыта ли дверь или нет
	private bool isOpen = false;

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

	/// Проиграть анимацию открытия/закрытия в зависимости от isOpen, сменить isOpen
	public void Interact(Player player)
	{
		if (isOpen)
		{
			animationPlayer.PlayBackwards("Open");
		} else
		{
			animationPlayer.Play("Open");
		}
		isOpen = !isOpen;
	}
}
