using Godot;
using System;

// Общий надкласс для всех компонентов с целью, чтобы было легче передавать её из VisibilityComponent
public abstract partial class TargetComponent : Node
{
	protected Node3D Target;

	public void SetTarget(Node3D target)
	{
		Target = target;
	}
}
