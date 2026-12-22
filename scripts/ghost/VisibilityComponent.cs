using Godot;
using System.Linq;
using Godot.Collections;

// Физическая область, просматривающая объекты внутри себя и передающая ближайший в нужные компоненты
[GlobalClass]
public partial class VisibilityComponent : Area3D
{
	private Node3D parentNode;

	// Найденная цель (ближайший объект)
	private Node3D Target;

	// компоненты для передавания
	[Export]
	public Godot.Collections.Array<TargetComponent> targetComponents;
	
	// обнаруженные объекты
	private Godot.Collections.Array<Node3D> detectedBodies = [];
	// Обнаруженный игрок
	private Player detectedPlayer = null;
	
	// Кулдаун проверки на видимость замеченных объектов
	[Export]
	private float alzheimerCooldown = 1;

	public override void _Ready()
	{
		parentNode = GetParent<Node3D>();
		BodyEntered += OnBodyEntered;
		BodyExited += OnBodyExited;

		var overlappingBodies = GetOverlappingBodies();
		for (int i = 0; i < overlappingBodies.Count; i++) 
			OnBodyEntered(overlappingBodies[i]);
			
		var t = new Timer() {
			OneShot = false,
			WaitTime = alzheimerCooldown,
		};
		t.Timeout += _updateSight;
		AddChild(t);
		t.Start();
	}
	
	[Export] 
	private RayCast3D _rayCast;
	
	private bool _hasLineOfSight(Node3D candidate)
	{	
		if ((GlobalPosition - candidate.GlobalPosition).Length() < 2) {
			return true;
		}
		
		if (_rayCast == null || candidate == null)
			return false;

		_rayCast.TargetPosition = _rayCast.ToLocal(candidate.GlobalPosition + Vector3.Up);
		_rayCast.ForceRaycastUpdate();

		if (!_rayCast.IsColliding())
			return true;

		return _rayCast.GetCollider() is Node hit && (hit == candidate || candidate.IsAncestorOf(hit));
	}
	
	private void _updateSight() {
		var overlappingBodies = GetOverlappingBodies();
		for (int i = 0; i < overlappingBodies.Count; i++) 
			OnBodyEntered(overlappingBodies[i]);
		
		for (int i = detectedBodies.Count - 1; i >= 0; i--)
		{
			if (!_hasLineOfSight(detectedBodies[i]))
			{
				detectedBodies.RemoveAt(i);
			}
		}

	}

	private void OnBodyEntered(Node3D body)
	{   
		
		var playerParent = NodeExtensions.GetParentOfType<Player>(body);
		if (playerParent != null) {
			detectedPlayer = playerParent;
			
			//GD.Print(playerParent.Name);
		} else {
			var idableParent = NodeExtensions.GetParentOfType<IDamageable>(body);
			if (idableParent != null) {
				detectedBodies.Add(idableParent as Node3D);
				//GD.Print((idableParent as Node3D).Name);
			}
		}
	}

	private void OnBodyExited(Node3D body)
	{
		if (body == detectedPlayer) {
			detectedPlayer = null;
		}
		detectedBodies.Remove(body);
	}

	public override void _Process(double delta)
	{
		
		for (int i = detectedBodies.Count - 1; i >= 0; i--)
		{
			if (!GodotObject.IsInstanceValid(detectedBodies[i]))
			{
				detectedBodies.RemoveAt(i);
			}
		}
		findTarget();
		foreach (var tc in targetComponents)
		{
			tc.SetTarget(Target);
		}
	}
	
	private Node3D _cycleTarget;
	
	private void findTarget() {
		if (detectedPlayer != null && !detectedPlayer.IsHidden()) {
			Target = detectedPlayer;
			return;
		}
		
		Node3D closest = null;
		if (detectedBodies != null && detectedBodies.Count != 0)
		{
			closest = detectedBodies.Aggregate((a, b) =>
			(a.Position - Position).Length() < (b.Position - Position).Length() ? 
			a : b); 
		}

		Target = closest;
		if (Target == null) {
			var cycle = GetTree().GetNodesInGroup("cycle");
			
			Target = _cycleTarget ??= _getRandomElement<Node>(cycle) as Node3D;
			
			if (((Target.GlobalPosition - GlobalPosition) * new Vector3(1, 0, 1)).Length() <= _minDistToCycleTarget) { // изменено
				Target = _cycleTarget = null;
			}
		}
	}
	
	// При бесцельной ходьбе
	[Export]
	private float _minDistToCycleTarget = 0.5f;
	
	private static T _getRandomElement<[MustBeVariant] T>(Array<T> array)
	{
		if (array == null || array.Count == 0)
		{
			GD.Print("ploho");
		}

		int randomIndex = GD.RandRange(0, array.Count - 1);
		return array[randomIndex];
	}
}
