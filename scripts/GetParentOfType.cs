using Godot;

/// Вспомогательный класс с полезными методами
public static class NodeExtensions
{
	/// Находит родителя ноды node типа T. Если нода уже нужного типа, 
	/// возвращает её. Если в дереве нет такого родителя, возвращает null
	public static T GetParentOfType<T>(this Node node) where T : class
	{
		Node current = node;

		while (current != null)
		{
			if (current is T typedParent)
			{
				return typedParent;
			}
			current = current.GetParent();
		}

		return null;
	}
}
