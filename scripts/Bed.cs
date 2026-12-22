using Godot;
using System;

// Кровать, в которой можно спрятаться
[GlobalClass]
public partial class Bed : StaticBody3D, IHideable
{
	[Export]
	private Marker3D _hidePosition;
	[Export]
	private Marker3D _standUpPosition;
	
	public Vector3 getHidePosition() => _hidePosition.GlobalPosition;
	public Vector3 getStandUpPosition() => _standUpPosition.GlobalPosition;
}
