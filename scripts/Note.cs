using Godot;
using System;

/// Записка, которую можно открывать, при этом она показывает содержание на CanvasLayer, и закрывать
/// , при этом она подбирается в инвентарь и увеличивает счётчик записок у игрока
[GlobalClass]
public partial class Note : StaticBody3D, IReadable, ICollectable
{
	/// Ссылка на canvasLayer для переключения видимости
	[Export]
	private CanvasLayer canvasLayer;

	/// Текст содержания
	[Export]
	private string text;

	/// Заносит текст содержания внутрь себя
	public override void _Ready()
	{
		canvasLayer.GetNode<RichTextLabel>("RichTextLabel").Text = text;
	}

	/// Открывает интерфейс содержания
	public void Open()
	{
		canvasLayer.Visible = true;
	}

	/// Закрывает интерфейс содержания, вызывает метод сбора в инвентарь
	public void Close()
	{
		OnCollect();
		canvasLayer.Visible = false;
	}

	/// Вызывается при сборе в инвентарь, т. е. по закрытии. Находит игрока через группы и вызывает у него
	/// метод добавления себя в инвентарь
	public void OnCollect()
	{
		(GetTree().GetFirstNodeInGroup("player") as Player).addNote(this);
		QueueFree();
	}

	/// Перенаправляет на Open(), в идеале не должен вызываться
	public void Interact(Player player)
	{
		Open();
		GD.Print("Use Open() instead of Interact() to open the note!");
	}
}
