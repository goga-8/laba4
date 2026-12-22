using Godot;
using System;

/// Интерфейс для всех объектов, которые можно читать
public interface IReadable : IInteractable {
	/// Вызывается при взаимодействии игрока, должен открывать читаемое содержание
	public abstract void Open();

	/// Вызывается при выходе интерфейса содержания, должен закрывать читаемое содержание
	public abstract void Close();
}
