using System;
using System.Globalization;
using System.IO;
using Godot;

public static class Helper
{
	public static StringName GetSavegameName(bool useBinarySerialization)
	{
		int num = -1;
		if (useBinarySerialization)
		{
			if (num >= 0)
			{
				return new StringName("savegame_" + num);
			}
			return new StringName("savegame");
		}
		if (num >= 0)
		{
			return new StringName("savegame_readable_" + num);
		}
		return new StringName("savegame_readable");
	}

	public static T GetChildOfType<T>(Node node, Func<T, bool> predicate = null) where T : Node
	{
		foreach (Node child in node.GetChildren())
		{
			if (child is T val && (predicate == null || predicate(val)))
			{
				return val;
			}
		}
		return null;
	}

	public static T GetChildOfTypeRecursive<T>(Node node, Func<T, bool> predicate = null) where T : Node
	{
		foreach (Node child in node.GetChildren())
		{
			if (child is T val && (predicate == null || predicate(val)))
			{
				return val;
			}
			T childOfTypeRecursive = GetChildOfTypeRecursive(child, predicate);
			if (childOfTypeRecursive != null)
			{
				return childOfTypeRecursive;
			}
		}
		return null;
	}

	public static void IterateChildrenRecursively<T>(Node node, Func<Node, bool> enter, Action<T> onChild) where T : Node
	{
		foreach (Node child in node.GetChildren())
		{
			if (child is T obj)
			{
				onChild(obj);
			}
			if (enter(child))
			{
				IterateChildrenRecursively(child, enter, onChild);
			}
		}
	}

	public static T GetParentOfType<T>(Node node) where T : Node
	{
		if (!node.IsValid())
		{
			return null;
		}
		Node parent = node.GetParent();
		while (parent.IsValid())
		{
			if (parent is T result)
			{
				return result;
			}
			parent = parent.GetParent();
		}
		return null;
	}

	public static IEntity GetEntityInParent(Node node)
	{
		if (!node.IsValid())
		{
			return null;
		}
		Node parent = node.GetParent();
		while (parent.IsValid())
		{
			if (parent is IEntity result)
			{
				return result;
			}
			parent = parent.GetParent();
		}
		return null;
	}

	public static void IterateParentsRecursively<T>(Node node, Func<Node, bool> enter, Action<T> onParent) where T : Node
	{
		Node parent = node.GetParent();
		if (parent != null)
		{
			if (parent is T obj)
			{
				onParent(obj);
			}
			if (enter(parent))
			{
				IterateParentsRecursively(parent, enter, onParent);
			}
		}
	}

	public static NetworkComponent FindNetworkComponentUp(Node node)
	{
		Node parent = node.GetParent();
		while (parent.IsValid())
		{
			NetworkComponent childOfType = GetChildOfType<NetworkComponent>(parent);
			if (childOfType.IsValid())
			{
				return childOfType;
			}
			parent = parent.GetParent();
		}
		return null;
	}

	public static bool IsParentOf(Node node, Node parent)
	{
		if (!node.IsValid())
		{
			return false;
		}
		Node node2 = node;
		while (node2.IsValid())
		{
			if (node2 == parent)
			{
				return true;
			}
			node2 = node2.GetParent();
		}
		return false;
	}

	public static string SnakeToTitle(string snakeCase)
	{
		if (string.IsNullOrEmpty(snakeCase))
		{
			return snakeCase;
		}
		string[] array = snakeCase.Split('_');
		TextInfo textInfo = CultureInfo.InvariantCulture.TextInfo;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = textInfo.ToTitleCase(array[i].ToLower());
		}
		return string.Join(" ", array);
	}

	public static string LoadDataFromAppData(string pathInAppdata)
	{
		try
		{
			string path = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData), pathInAppdata);
			if (File.Exists(path))
			{
				return File.ReadAllText(path);
			}
		}
		catch (Exception)
		{
		}
		return null;
	}

	public static int ConvertMetersToUserUnits(float meters)
	{
		int num = 0;
		if (SettingsManager.Current.General.UseMetricUnits)
		{
			return (int)meters;
		}
		return ConvertMetersToFeet(meters);
	}

	public static int ConvertMetersToFeet(float meters)
	{
		int num = (int)(meters * 3.281f);
		if (num < 0)
		{
			num = 0;
		}
		return num;
	}

	public static int GetCalendarWeekAndYear()
	{
		return GetCalendarWeekAndYear(DateTime.UtcNow);
	}

	public static int GetCalendarWeekAndYear(DateTime date)
	{
		int weekOfYear = ISOWeek.GetWeekOfYear(date);
		int year = ISOWeek.GetYear(date);
		return weekOfYear * 10000 + year;
	}

	public static int GetSecondsUntilNextWeek()
	{
		DateTime utcNow = DateTime.UtcNow;
		int num = (int)(1 - utcNow.DayOfWeek + 7) % 7;
		if (num == 0)
		{
			num = 7;
		}
		return (int)(utcNow.Date.AddDays(num) - utcNow).TotalSeconds;
	}
}
