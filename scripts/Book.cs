using Godot;
using System;

/// Книга, которую можно открывать, при этом она показывает содержание на CanvasLayer, и закрывать
[GlobalClass]
public partial class Book : StaticBody3D, IInteractable, IReadable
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

	/// Закрывает интерфейс содержания
	public void Close()
	{
		canvasLayer.Visible = false;
	}

	/// Перенаправляет на Open(), в идеале не должен вызываться
	public void Interact(Player player)
	{
		Open();
		GD.Print("Use Open() instead of Interact() to open the book!");
	}

	/// Открывает интерфейс содержания
	public void Open()
	{
		canvasLayer.Visible = true;
	}
}
