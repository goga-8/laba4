using Godot;
using System;

/// Игрок с первым лицом. Умеет ходить по горизонтали, взаимодействовать с объектами, дамажить и читать их,
/// если они это поддерживают. Имеет инвентарь
[GlobalClass]
public partial class Player : CharacterBody3D
{
	private float gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();
	[Export]
	private float Speed = 5.0f;
	[Export]
	private float MouseSensitivity = 0.002f;

	/// Список вещей в инвентаре игрока
	[Export]
	private Godot.Collections.Array<Node> Inventory = [];

	/// Заблокированы ли перемещение и вращение (для интерфейсов читаемых объектов)
	private bool locked = false;
	
	private bool hidden = false;

	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	/// Двигает игрока, если движение не заблокировано
	public override void _PhysicsProcess(double delta)
	{
		if (!locked && !hidden)
		{
			Vector3 velocity = Velocity;
			velocity.Y -= gravity * (float)delta;

			Vector2 input = Input.GetVector("left", "right", "forward", "backward");
			Vector3 movementDirection = Transform.Basis * new Vector3(input.X, 0, input.Y);
			velocity.X = movementDirection.X * Speed;
			velocity.Z = movementDirection.Z * Speed;
			
			Velocity = velocity;
			MoveAndSlide();
		}
	}

	/// Объект, на который смотрит игрок как IInteractable
	private IInteractable interactableCollider;
	/// Объект, на который смотрит игрок как IDamageable
	private IDamageable damageableCollider;

	/// Совершает raycast для нахождения предметов для разных типов взаимодействия и выводит
	/// подсказки на экран
	public override void _Process(double delta)
	{
		Label label = GetNode<Label>("CanvasLayer/CameraLabel");
		RayCast3D rayCast = GetNode<RayCast3D>("Camera3D/RayCast3D");
		rayCast.ForceRaycastUpdate();
		var collider = rayCast.GetCollider() as Node;
		interactableCollider = collider == null ? null : 
				NodeExtensions.GetParentOfType<IInteractable>(collider);
		damageableCollider = collider == null ? null : 
				NodeExtensions.GetParentOfType<IDamageable>(collider);
		
		if (interactableCollider != null)
		{
			label.Text = $"Press 'E' to interact with {(interactableCollider as Node).Name}";
		} else
		{
			label.Text = "";
		}
	}

	/// Количество наносимого урона при совершении действия attack. См. _Input()
	[Export]
	private int damage = 10;

	/// Вращает камеру с мышкой, если поворот не заблокирован, выходит на quit (Escape), если не locked, 
	/// иначе выходит из интерфейса читаемого объекта, на interact (E) взаимодействует с объектом, на 
	/// который смотрит игрок, если нужный объект есть, на attack (LMB) бьёт объект, на 
	/// который смотрит игрок, если нужный объект есть.
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseMotion mouseMotion && !locked)
		{
			RotateY(-mouseMotion.Relative.X * MouseSensitivity);

			Camera3D camera = GetNode<Camera3D>("Camera3D");
			camera.RotateX(-mouseMotion.Relative.Y * MouseSensitivity);
			Vector3 cameraRotation = camera.Rotation;
			cameraRotation.X = Mathf.Clamp(cameraRotation.X, Mathf.DegToRad(-70), Mathf.DegToRad(70));
			camera.Rotation = cameraRotation;
		}
		if (@event.IsActionPressed("quit"))
		{
			if (hidden) {
				Unhide();
			} else if (locked)
			{
				(interactableCollider as IReadable).Close();
				locked = false;
			}
			else
			{
				GetTree().Quit();
			}
		}
		if (@event.IsActionPressed("interact"))
		{
			if (interactableCollider != null && interactableCollider is IReadable r)
			{
				r.Open();
				locked = true;
			} 
			else
			{
				interactableCollider?.Interact(this);
			}
		}
		if (@event.IsActionPressed("attack"))
		{
			damageableCollider?.TakeDamage(damage);
		}
	}

	/// Сслыка на ноду, отображающую количество найденных записок
	[Export]
	private Label noteNumberLabel;

	/// Добавить записку в инвентарь, обновить счётчик записок
	public void addNote(Note note)
	{
		Inventory.Add(note);
		noteNumberLabel.Text = Inventory.Count + "/8";
		if (Inventory.Count == 8) {
			GD.Print("ПОБЕДА!!!!!!!!!!!!!!!!!!!");
			GetTree().Quit();
		}
	}
	
	public bool IsHidden() => hidden;
	
	private IHideable hidingPlace = null;
	
	public void Hide(IHideable hidingPlace) {
		hidden = true;
		Position = hidingPlace.getHidePosition();
		this.hidingPlace = hidingPlace;
	}
	
	public void Unhide() {
		hidden = false;
		Position = hidingPlace.getStandUpPosition();
		hidingPlace = null;
	}
}
