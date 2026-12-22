using Godot;

[GlobalClass]
// Компонент, отвечающий за передвижение. Если Компонент зреня передаёт сюда цель, то объект движется
// к ней до достижения критического радиуса. Если цели нет - идёт в центр карты
public partial class MoveComponent : TargetComponent
{
	protected CharacterBody3D parentNode;

	// модуль скорости движения
	[Export]
	public float Speed = 1f;

	// критическое расстояние
	[Export]
	protected float StopRadius { get; set; }= 0.5f;

	public override void _Ready()
	{
		if (GetParent() is CharacterBody3D p)
		{
			parentNode = p;
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		if (parentNode != null)
		{
			Move(parentNode);
		}
	}

	// Если Компонент зреня передаёт сюда цель, то объект движется
	// к ней до достижения критического радиуса.
	private void Move(CharacterBody3D p)
	{
		Vector3 diff;
		if (Target == null && !GodotObject.IsInstanceValid(Target)) {
			parentNode.Velocity = Vector3.Zero;
			return;
		} else {
			diff = Target.GlobalPosition - parentNode.GlobalPosition;
		}

		Vector3 direction = diff.Normalized();
		if (diff.Length() > StopRadius)
		{
			Vector3 velocity = new Vector3(
				direction.X,
				.0f,
				direction.Z
			) * Speed;
			parentNode.Velocity = velocity;
			parentNode.MoveAndSlide();
		}
		else 
			parentNode.Velocity = Vector3.Zero;
	}
}
