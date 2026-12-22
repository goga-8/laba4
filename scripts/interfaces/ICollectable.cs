using Godot;
using System;

/// Интерфейс для всех объектов, который можно забрать в инвентарь
public interface ICollectable : IInteractable {
	/// Вызывается при подбирании объекта
	public abstract void OnCollect();
}
