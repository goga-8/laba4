using Godot;
using System;

// Интерфейс для всех объектов, с которыми можно взаимодействовать
public interface IInteractable {
	/// Вызывается при взаимодействии от игрока
	public abstract void Interact(Player player);
}
