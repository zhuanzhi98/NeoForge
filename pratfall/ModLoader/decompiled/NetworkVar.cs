using System;
using System.Collections.Generic;
using Godot;

public abstract class NetworkVar<T> : NetworkVarBase
{
	protected T _value;

	protected T _stagedValue;

	public T Value
	{
		get
		{
			return _value;
		}
		set
		{
			if (base.IsAlive && !EqualityComparer<T>.Default.Equals(_value, value))
			{
				_value = value;
				base.HasDefaultValue = false;
				Network.ComponentManager.UpdateNetworkVarUpdateId(this);
				SetDirty();
				TriggerOnValueChanged(value);
			}
		}
	}

	public event Action<T> OnValueChanged;

	public event Action<T> OnRemoteValueChanged;

	public NetworkVar(T value = default(T))
	{
		_value = value;
		base.IsDirty = false;
	}

	public void SetValueNoNotify(T value)
	{
		_value = value;
	}

	public override void ApplyData()
	{
		if (base.IsAlive && SetValueIfChanged(_stagedValue))
		{
			base.IsDirty = false;
			TriggerAllOnValueChangedActions(_value);
		}
	}

	protected virtual bool SetValueIfChanged(T value)
	{
		if (EqualityComparer<T>.Default.Equals(_value, value))
		{
			return false;
		}
		base.HasUnappliedValueChange = true;
		_value = value;
		return true;
	}

	protected virtual void TriggerOnValueChanged(T value)
	{
		if (base.IsAlive)
		{
			this.OnValueChanged?.Invoke(value);
		}
	}

	protected virtual void TriggerAllOnValueChangedActions(T value)
	{
		if (base.IsAlive)
		{
			this.OnValueChanged?.Invoke(value);
			this.OnRemoteValueChanged?.Invoke(value);
		}
	}

	public static implicit operator T(NetworkVar<T> netVar)
	{
		return netVar.Value;
	}

	public override string ToString()
	{
		if (_value is NetworkComponent networkComponent)
		{
			return networkComponent.ToString();
		}
		if (!(_value is Node node))
		{
			return _value?.ToString();
		}
		if (this is NetworkVarNode networkVarNode && networkVarNode.ReferenceNetworkComponent.IsValid())
		{
			string networkPath = Network.ComponentManager.GetNetworkPath(node, networkVarNode.ReferenceNetworkComponent.NetworkId);
			return $"{networkPath} (Ref: {networkVarNode.ReferenceNetworkComponent})";
		}
		return Network.ComponentManager.GetNetworkPath(node);
	}
}
