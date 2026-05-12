using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/gameplay/manager/LiveSplitManager.cs")]
public class LiveSplitManager : Node, ILifecycleHandler
{
	public new class MethodName : Node.MethodName
	{
		public static readonly StringName OnEnterTree = "OnEnterTree";

		public new static readonly StringName Connect = "Connect";

		public new static readonly StringName Disconnect = "Disconnect";

		public static readonly StringName OnDestroy = "OnDestroy";

		public static readonly StringName StartTimer = "StartTimer";

		public static readonly StringName Split = "Split";

		public new static readonly StringName _Notification = "_Notification";
	}

	public new class PropertyName : Node.PropertyName
	{
		public static readonly StringName IsConnectedAndEnabled = "IsConnectedAndEnabled";
	}

	public new class SignalName : Node.SignalName
	{
	}

	public static LiveSplitManager Instance;

	private const string ServerName = ".";

	private const string PipeName = "LiveSplit";

	private const string ResetCmd = "reset";

	private const string StartTimerCmd = "starttimer";

	private const string SplitCmd = "split";

	private NamedPipeClientStream _client;

	private StreamWriter _writer;

	public bool IsConnectedAndEnabled
	{
		get
		{
			if (_writer != null && _client != null)
			{
				return _client.IsConnected;
			}
			return false;
		}
	}

	public void OnEnterTree()
	{
		Instance = this;
	}

	public void Connect()
	{
		if (IsConnectedAndEnabled)
		{
			Disconnect();
		}
		try
		{
			_client = new NamedPipeClientStream(".", "LiveSplit", PipeDirection.InOut);
			_client.Connect(5000);
			if (_client.IsConnected)
			{
				_writer = new StreamWriter(_client);
			}
		}
		catch
		{
			Disconnect();
		}
	}

	public void Disconnect()
	{
		if (_writer != null)
		{
			try
			{
				_writer.Close();
			}
			catch
			{
			}
		}
		if (_client != null && _client.IsConnected)
		{
			try
			{
				_client.Close();
			}
			catch
			{
			}
		}
	}

	public void OnDestroy()
	{
		Disconnect();
	}

	public void StartTimer()
	{
		if (IsConnectedAndEnabled)
		{
			try
			{
				_writer.WriteLine("reset");
				_writer.WriteLine("starttimer");
				_writer.Flush();
			}
			catch
			{
			}
		}
	}

	public void Split(string name)
	{
		if (IsConnectedAndEnabled)
		{
			try
			{
				_writer.WriteLine("setcurrentsplitname " + name);
				_writer.WriteLine("split");
				_writer.Flush();
			}
			catch
			{
			}
		}
	}

	public override void _Notification(int what)
	{
		ProcessNotification(what);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(7)
		{
			new MethodInfo(MethodName.OnEnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Connect, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Disconnect, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.OnDestroy, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.StartTimer, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Split, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.String, "name", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Notification, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Int, "what", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName.OnEnterTree && args.Count == 0)
		{
			OnEnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Connect && args.Count == 0)
		{
			Connect();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Disconnect && args.Count == 0)
		{
			Disconnect();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.OnDestroy && args.Count == 0)
		{
			OnDestroy();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.StartTimer && args.Count == 0)
		{
			StartTimer();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Split && args.Count == 1)
		{
			Split(VariantUtils.ConvertTo<string>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Notification && args.Count == 1)
		{
			_Notification(VariantUtils.ConvertTo<int>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName.OnEnterTree)
		{
			return true;
		}
		if (method == MethodName.Connect)
		{
			return true;
		}
		if (method == MethodName.Disconnect)
		{
			return true;
		}
		if (method == MethodName.OnDestroy)
		{
			return true;
		}
		if (method == MethodName.StartTimer)
		{
			return true;
		}
		if (method == MethodName.Split)
		{
			return true;
		}
		if (method == MethodName._Notification)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.IsConnectedAndEnabled)
		{
			value = VariantUtils.CreateFrom<bool>(IsConnectedAndEnabled);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Bool, PropertyName.IsConnectedAndEnabled, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public LifecycleUpdateType GetUpdateType()
	{
		return LifecycleUpdateType.None;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ProcessNotification(int what)
	{
		LifecycleHelper.ProcessNotification(this, this, what);
	}
}
