using Godot;
using System;

// Шкаф, в котором можно спрятаться
[GlobalClass]
public partial class Wardrobe : StaticBody3D, IHideable
{
	[Export]
	private Marker3D _hidePosition;
	[Export]
	private Marker3D _standUpPosition;
	
	public Vector3 getHidePosition() => _hidePosition.GlobalPosition;
	public Vector3 getStandUpPosition() => _standUpPosition.GlobalPosition;
}
