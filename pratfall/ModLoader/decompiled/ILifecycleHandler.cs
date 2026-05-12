public interface ILifecycleHandler
{
	LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.None;
	}

	void OnEnterTree()
	{
	}

	void OnReady()
	{
	}

	void OnStart()
	{
	}

	void OnUpdate(double delta)
	{
	}

	void OnPhysicsUpdate(double delta)
	{
	}

	void OnExitTree()
	{
	}

	void OnDestroy()
	{
	}
}
