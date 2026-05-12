using Godot;

public struct NetworkSpawnResult(Node rootNode = null, NetworkComponent networkComponent = null)
{
	public static readonly NetworkSpawnResult Invalid;

	public Node RootNode = rootNode;

	public NetworkComponent NetworkComponent = networkComponent;

	public bool IsValid()
	{
		if (RootNode != null)
		{
			return NetworkComponent != null;
		}
		return false;
	}
}
