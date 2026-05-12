using Godot;

public static class LifecycleHelper
{
	public static bool BlockAllNotifications;

	public static void ProcessNotification(ILifecycleHandler handler, int what)
	{
		ProcessNotification(handler, (Node)handler, what);
	}

	public static void ProcessNotification(ILifecycleHandler handler, Node node, int what)
	{
		if (BlockAllNotifications)
		{
			return;
		}
		try
		{
			switch (what)
			{
			case 10:
				if (handler is IComponent component)
				{
					component.RegisterComponent();
				}
				handler.OnEnterTree();
				break;
			case 13:
				LifecycleManager.Instance.Register(handler);
				handler.OnReady();
				break;
			case 17:
				handler.OnUpdate(node.GetProcessDeltaTime());
				break;
			case 16:
				handler.OnPhysicsUpdate(node.GetPhysicsProcessDeltaTime());
				break;
			case 11:
				handler.OnExitTree();
				break;
			case 1:
				LifecycleManager.Instance.Unregister(handler);
				handler.OnDestroy();
				break;
			}
		}
		catch
		{
		}
	}
}
