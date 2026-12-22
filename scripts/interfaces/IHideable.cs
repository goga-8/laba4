using Godot;
using System;

// Для объектов, в которых можно спрятаться. У игрока это лочит позицию и помещает его в конкретное место.
public interface IHideable : IInteractable
{
	public abstract Vector3 getHidePosition();
	public abstract Vector3 getStandUpPosition();
	
	void IInteractable.Interact(Player player) {
		if (!player.IsHidden()) {
			player.Hide(this);
		} else {
			player.Unhide();
		}
	}
}
