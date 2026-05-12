using System;
using System.Collections.Generic;
using System.ComponentModel;
using Godot;
using Godot.Bridge;
using Godot.NativeInterop;

[GlobalClass]
[ScriptPath("res://scripts/ui/controls/PlayerJourneyGraph.cs")]
public class PlayerJourneyGraph : Control
{
	public new class MethodName : Control.MethodName
	{
		public new static readonly StringName _EnterTree = "_EnterTree";

		public static readonly StringName Reset = "Reset";

		public static readonly StringName ClearBiomeBackgrounds = "ClearBiomeBackgrounds";

		public static readonly StringName ClearBiomeMarkers = "ClearBiomeMarkers";

		public static readonly StringName ClearPlayerFaces = "ClearPlayerFaces";

		public static readonly StringName SetupBiomeMarkers = "SetupBiomeMarkers";

		public static readonly StringName SetupPlayerFaces = "SetupPlayerFaces";

		public static readonly StringName SetupBiomeBackgrounds = "SetupBiomeBackgrounds";

		public static readonly StringName GetTimeScaleForTime = "GetTimeScaleForTime";

		public new static readonly StringName _Process = "_Process";

		public static readonly StringName CheckForDeathMarkers = "CheckForDeathMarkers";

		public static readonly StringName BounceControl = "BounceControl";

		public static readonly StringName BounceBiomeMarker = "BounceBiomeMarker";

		public new static readonly StringName _Draw = "_Draw";

		public static readonly StringName ConvertPlayerPositionToCanvasPositionWithOffset = "ConvertPlayerPositionToCanvasPositionWithOffset";

		public static readonly StringName ConvertPlayerPositionToCanvasPosition = "ConvertPlayerPositionToCanvasPosition";
	}

	public new class PropertyName : Control.PropertyName
	{
		public static readonly StringName DepthToPixel = "DepthToPixel";

		public static readonly StringName DurationToDraw = "DurationToDraw";

		public static readonly StringName PlayAudio = "PlayAudio";

		public static readonly StringName LoadSampleData = "LoadSampleData";

		public static readonly StringName BiomeBackgroundParent = "BiomeBackgroundParent";

		public static readonly StringName ScrollContainer = "ScrollContainer";

		public static readonly StringName ScrollTargetWindow = "ScrollTargetWindow";

		public static readonly StringName ScrollContent = "ScrollContent";

		public static readonly StringName DepthText = "DepthText";

		public static readonly StringName DepthMeterControl = "DepthMeterControl";

		public static readonly StringName PlayerFaceScene = "PlayerFaceScene";

		public static readonly StringName DeathMarkerScene = "DeathMarkerScene";

		public static readonly StringName BiomeMarkerScene = "BiomeMarkerScene";

		public static readonly StringName GrassTexture = "GrassTexture";

		public static readonly StringName DeathSlowDownTimespanBefore = "DeathSlowDownTimespanBefore";

		public static readonly StringName DeathSlowDownTimespanAfter = "DeathSlowDownTimespanAfter";

		public static readonly StringName DeathSound = "DeathSound";

		public static readonly StringName FlagpoleSound = "FlagpoleSound";

		public static readonly StringName SlowdownCurve = "SlowdownCurve";

		public static readonly StringName DistanceToBiomeMarker = "DistanceToBiomeMarker";

		public static readonly StringName StartBiomeMarker = "StartBiomeMarker";

		public static readonly StringName DepthBarControl = "DepthBarControl";

		public static readonly StringName EndBiomeConfig = "EndBiomeConfig";

		public static readonly StringName EndBiomeDepthScale = "EndBiomeDepthScale";

		public static readonly StringName _isActive = "_isActive";

		public static readonly StringName _currentTime = "_currentTime";

		public static readonly StringName _targetTime = "_targetTime";

		public static readonly StringName _maxTime = "_maxTime";

		public static readonly StringName _endBiomeDepthInPixels = "_endBiomeDepthInPixels";

		public static readonly StringName _lineBuffer = "_lineBuffer";
	}

	public new class SignalName : Control.SignalName
	{
	}

	[Export(PropertyHint.None, "")]
	public float DepthToPixel = 2f;

	[Export(PropertyHint.None, "")]
	public float DurationToDraw = 5f;

	[Export(PropertyHint.None, "")]
	public bool PlayAudio = true;

	[Export(PropertyHint.None, "")]
	public bool LoadSampleData;

	[Export(PropertyHint.None, "")]
	public Control BiomeBackgroundParent;

	[Export(PropertyHint.None, "")]
	public ScrollContainer ScrollContainer;

	[Export(PropertyHint.None, "")]
	public Control ScrollTargetWindow;

	[Export(PropertyHint.None, "")]
	public Control ScrollContent;

	[Export(PropertyHint.None, "")]
	public Label DepthText;

	[Export(PropertyHint.None, "")]
	public Control DepthMeterControl;

	[Export(PropertyHint.None, "")]
	public PackedScene PlayerFaceScene;

	[Export(PropertyHint.None, "")]
	public PackedScene DeathMarkerScene;

	[Export(PropertyHint.None, "")]
	public PackedScene BiomeMarkerScene;

	[Export(PropertyHint.None, "")]
	public TextureRect GrassTexture;

	[Export(PropertyHint.None, "")]
	public float DeathSlowDownTimespanBefore = 0.01f;

	[Export(PropertyHint.None, "")]
	public float DeathSlowDownTimespanAfter = 0.1f;

	[Export(PropertyHint.None, "")]
	public AudioClip DeathSound;

	[Export(PropertyHint.None, "")]
	public AudioClip FlagpoleSound;

	[Export(PropertyHint.None, "")]
	public Curve SlowdownCurve;

	[Export(PropertyHint.None, "")]
	public float DistanceToBiomeMarker = 20f;

	[Export(PropertyHint.None, "")]
	public BiomeMarkerControl StartBiomeMarker;

	[Export(PropertyHint.None, "")]
	public Control DepthBarControl;

	[Export(PropertyHint.None, "")]
	public BiomeConfig EndBiomeConfig;

	[Export(PropertyHint.None, "")]
	public float EndBiomeDepthScale = 5f;

	public Action<float> OnDepthChanged;

	private Action _onComplete;

	private bool _isActive;

	private readonly Dictionary<Player, List<List<(Vector4, bool)>>> _playerPositions = new Dictionary<Player, List<List<(Vector4, bool)>>>();

	private readonly Dictionary<Player, Control> _playerFaces = new Dictionary<Player, Control>();

	private readonly Dictionary<float, (TextureRect, BiomeConfig)> _biomeBackgrounds = new Dictionary<float, (TextureRect, BiomeConfig)>();

	private readonly Dictionary<BiomeDepthMapping, BiomeMarkerControl> _biomeMarkers = new Dictionary<BiomeDepthMapping, BiomeMarkerControl>();

	private float _currentTime;

	private float _targetTime;

	private float _maxTime;

	private readonly List<Control> _deathMarkers = new List<Control>();

	private int _endBiomeDepthInPixels = -1;

	private readonly List<Vector2> _line = new List<Vector2>(64);

	private Vector2[] _lineBuffer = new Vector2[1024];

	public override void _EnterTree()
	{
		base._EnterTree();
		LoadSampleData = false;
	}

	private void Reset()
	{
		_onComplete = null;
		_playerPositions.Clear();
		_currentTime = 0f;
		_targetTime = 0f;
		_maxTime = 0f;
		_endBiomeDepthInPixels = -1;
		ClearPlayerFaces();
		foreach (Control deathMarker in _deathMarkers)
		{
			deathMarker.QueueFree();
		}
		_deathMarkers.Clear();
		ClearBiomeBackgrounds();
		ClearBiomeMarkers();
	}

	private void ClearBiomeBackgrounds()
	{
		foreach (KeyValuePair<float, (TextureRect, BiomeConfig)> biomeBackground in _biomeBackgrounds)
		{
			biomeBackground.Value.Item1.QueueFree();
		}
		_biomeBackgrounds.Clear();
	}

	private void ClearBiomeMarkers()
	{
		foreach (KeyValuePair<BiomeDepthMapping, BiomeMarkerControl> biomeMarker in _biomeMarkers)
		{
			biomeMarker.Value.QueueFree();
		}
		_biomeMarkers.Clear();
	}

	private void ClearPlayerFaces()
	{
		foreach (KeyValuePair<Player, Control> playerFace in _playerFaces)
		{
			playerFace.Value.QueueFree();
		}
		_playerFaces.Clear();
	}

	public void Load(Action onComplete = null)
	{
		Reset();
		_isActive = true;
		_currentTime = 0f;
		_onComplete = onComplete;
		if (!LoadSampleData)
		{
			foreach (Player item3 in PlayerManager.Instance.GetAllPlayer())
			{
				List<List<(Vector4, bool)>> positionsGraphs = item3.PlayerJourneyRecordComponent.PositionsGraphs;
				_playerPositions.Add(item3, positionsGraphs);
				_maxTime = Mathf.Max(_maxTime, item3.PlayerJourneyRecordComponent.GetTotalTime());
			}
		}
		else
		{
			int num = 200;
			foreach (Player item4 in PlayerManager.Instance.GetAllPlayer())
			{
				Vector3 zero = Vector3.Zero;
				Vector3 vector = Vector3.Down;
				List<List<(Vector4, bool)>> list = new List<List<(Vector4, bool)>>();
				list.Add(new List<(Vector4, bool)>());
				float num2 = 0f;
				for (int i = 0; i < num; i++)
				{
					(Vector4, bool) item = (new Vector4(zero.X, zero.Y, zero.Z, num2), false);
					list[list.Count - 1].Add(item);
					zero += vector * 15f;
					num2 += 5f;
					if (GD.RandRange(0, 100) < 5)
					{
						for (int j = 0; j < 5; j++)
						{
							(Vector4, bool) item2 = (new Vector4(zero.X, zero.Y, zero.Z, num2), true);
							list[list.Count - 1].Add(item2);
							zero += vector * 15f;
							num2 += 5f;
						}
						Vector3 zero2 = Vector3.Zero;
						zero2.X = GD.RandRange(-1, 1);
						zero2.Y = GD.RandRange(-1, 0);
						zero2.Z = GD.RandRange(-1, 1);
						zero2 = zero2.Normalized();
						zero += zero2 * 30f;
						list.Add(new List<(Vector4, bool)>());
					}
					Vector3 zero3 = Vector3.Zero;
					zero3.X = GD.RandRange(-1, 1);
					zero3.Y = GD.RandRange(-1, 0);
					zero3.Z = GD.RandRange(-1, 1);
					zero3 = zero3.Normalized();
					vector = (vector + zero3 * 4f).Normalized();
				}
				_playerPositions.Add(item4, list);
				_maxTime = Mathf.Max(_maxTime, num2);
			}
		}
		DeferredManager.Instance.Schedule(delegate
		{
			SetupBiomeMarkers();
			SetupPlayerFaces();
			SetupBiomeBackgrounds();
		});
	}

	private void SetupBiomeMarkers()
	{
		ClearBiomeMarkers();
		BiomeDepthMapping[] biomeConfigDepths = ProceduralCaveComponent.Instance.GetBiomeConfigDepths();
		foreach (BiomeDepthMapping biomeDepthMapping in biomeConfigDepths)
		{
			if (biomeDepthMapping.Biome == EndBiomeConfig)
			{
				_endBiomeDepthInPixels = (int)((float)biomeDepthMapping.MinWorldDepth * DepthToPixel + GrassTexture.Size.Y);
			}
		}
		List<Node> instances = NodeInstanceRegistry.Instance.GetInstances(typeof(BiomeFlagPoleComponent));
		biomeConfigDepths = ProceduralCaveComponent.Instance.GetBiomeConfigDepths();
		foreach (BiomeDepthMapping biomeDepthMapping2 in biomeConfigDepths)
		{
			foreach (Node item in instances)
			{
				if (((BiomeFlagPoleComponent)item).BiomeDepthMapping == biomeDepthMapping2)
				{
					Vector3 globalPosition = ((Node3D)item).GlobalPosition;
					BiomeMarkerControl biomeMarkerControl = (BiomeMarkerControl)BiomeMarkerScene.Instantiate(PackedScene.GenEditState.Disabled);
					biomeMarkerControl.Position = ConvertPlayerPositionToCanvasPosition(globalPosition) - biomeMarkerControl.PivotOffset;
					ScrollContent.AddChild(biomeMarkerControl, forceReadableName: false, InternalMode.Disabled);
					biomeMarkerControl.IconGray.Visible = true;
					biomeMarkerControl.IconColor.Visible = false;
					biomeMarkerControl.IconColor.Texture = ((BiomeFlagPoleComponent)item).FlagPoleIcon;
					biomeMarkerControl.IconGray.Texture = biomeMarkerControl.IconColor.Texture;
					biomeMarkerControl.HasBounced = false;
					biomeMarkerControl.WorldPosition = globalPosition;
					biomeMarkerControl.IsYarnBall = biomeDepthMapping2.Biome == EndBiomeConfig;
					_biomeMarkers.Add(biomeDepthMapping2, biomeMarkerControl);
				}
			}
		}
		BounceBiomeMarker(StartBiomeMarker);
	}

	private void SetupPlayerFaces()
	{
		ClearPlayerFaces();
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			PlayerFaceControl playerFaceControl = (PlayerFaceControl)PlayerFaceScene.Instantiate(PackedScene.GenEditState.Disabled);
			playerFaceControl.Position = ConvertPlayerPositionToCanvasPosition(new Vector3(0f, 0f, 0f)) - playerFaceControl.PivotOffset;
			playerFaceControl.Icon.Modulate = item.GetColor();
			Helper.GetChildOfTypeRecursive<Label>(playerFaceControl).Text = item.GetPlayerName();
			_playerFaces.Add(item, playerFaceControl);
			ScrollContent.AddChild(playerFaceControl, forceReadableName: false, InternalMode.Disabled);
		}
	}

	private void SetupBiomeBackgrounds()
	{
		ClearBiomeBackgrounds();
		CustomGameSettingsBiomeLength gameSettings = CustomGameManager.GetGameSettings(CustomGameSettings.BiomeLength, CustomGameSettingsBiomeLength.Default);
		float num = 0f;
		BiomeDepthMapping[] biomeConfigDepths = ProceduralCaveComponent.Instance.GetBiomeConfigDepths();
		foreach (BiomeDepthMapping biomeDepthMapping in biomeConfigDepths)
		{
			TextureRect textureRect = new TextureRect();
			textureRect.StretchMode = TextureRect.StretchModeEnum.Tile;
			textureRect.ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize;
			float num2 = (float)(biomeDepthMapping.MaxWorldDepth - biomeDepthMapping.MinWorldDepth) * DepthToPixel;
			if (gameSettings == CustomGameSettingsBiomeLength.Infinite)
			{
				num2 = 600f * DepthToPixel;
				foreach (Player item in PlayerManager.Instance.GetAllPlayer())
				{
					if (item.IsValid() && item.DepthScoreComponent.IsValid())
					{
						num2 = Mathf.Max(num2, item.DepthScoreComponent.MaxDepth * DepthToPixel + 1000f);
					}
				}
			}
			if (biomeDepthMapping.Biome == EndBiomeConfig)
			{
				num2 *= EndBiomeDepthScale;
			}
			textureRect.CustomMinimumSize = new Vector2(0f, num2);
			textureRect.Texture = biomeDepthMapping.Biome.BackgroundTexture;
			textureRect.SelfModulate = biomeDepthMapping.Biome.BackgroundTextureColor;
			BiomeBackgroundParent.AddChild(textureRect, forceReadableName: false, InternalMode.Disabled);
			_biomeBackgrounds.Add(biomeDepthMapping.MinWorldDepth, (textureRect, biomeDepthMapping.Biome));
			num += num2;
			if (gameSettings == CustomGameSettingsBiomeLength.Infinite)
			{
				break;
			}
		}
		num = Mathf.Max(num, ScrollContainer.Size.Y);
		ScrollContent.CustomMinimumSize = new Vector2(0f, num);
	}

	private float GetTimeScaleForTime(float time)
	{
		float num = _maxTime / DurationToDraw * DeathSlowDownTimespanBefore;
		float num2 = _maxTime / DurationToDraw * DeathSlowDownTimespanAfter;
		float num3 = Mathf.Clamp(time / DurationToDraw, 0f, 1f) * _maxTime;
		foreach (KeyValuePair<Player, List<List<(Vector4, bool)>>> playerPosition in _playerPositions)
		{
			foreach (List<(Vector4, bool)> item in playerPosition.Value)
			{
				foreach (var item2 in item)
				{
					if (item2.Item2)
					{
						if (item2.Item1.W > num3 - num2 && item2.Item1.W <= num3 + num)
						{
							float value = (num3 + num - item2.Item1.W) / (num + num2);
							return SlowdownCurve.Sample(Mathf.Clamp(value, 0f, 1f));
						}
						break;
					}
				}
			}
		}
		return 1f;
	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		if (!_isActive)
		{
			return;
		}
		if (_currentTime < DurationToDraw)
		{
			_currentTime += (float)delta * GetTimeScaleForTime(_currentTime);
			float num = Mathf.Clamp(_currentTime / DurationToDraw, 0f, 1f) * _maxTime;
			if (!_targetTime.ApproximatelyEqual(num))
			{
				float targetTime = _targetTime;
				_targetTime = num;
				CheckForDeathMarkers(targetTime, _targetTime);
				QueueRedraw();
			}
		}
		else
		{
			_isActive = false;
			_currentTime = 0f;
			_onComplete?.Invoke();
		}
	}

	private void CheckForDeathMarkers(float oldTargetTime, float targetTime)
	{
		foreach (KeyValuePair<Player, List<List<(Vector4, bool)>>> playerPosition in _playerPositions)
		{
			foreach (List<(Vector4, bool)> item in playerPosition.Value)
			{
				for (int i = 0; i < item.Count; i++)
				{
					if (!item[i].Item2)
					{
						continue;
					}
					(Vector4, bool) tuple = item[i];
					if (tuple.Item1.W > oldTargetTime && tuple.Item1.W <= targetTime)
					{
						PlayerFaceControl playerFaceControl = (PlayerFaceControl)DeathMarkerScene.Instantiate(PackedScene.GenEditState.Disabled);
						playerFaceControl.Icon.Modulate = playerPosition.Key.GetColor();
						playerFaceControl.Position = ConvertPlayerPositionToCanvasPosition(new Vector3(tuple.Item1.X, tuple.Item1.Y, tuple.Item1.Z)) - playerFaceControl.PivotOffset;
						ScrollContent.AddChild(playerFaceControl, forceReadableName: false, InternalMode.Disabled);
						_deathMarkers.Add(playerFaceControl);
						BounceControl(playerFaceControl, 0.1f, 0.4f, Colors.Red);
						if (PlayAudio)
						{
							DeathSound.Play();
						}
					}
					break;
				}
			}
		}
	}

	private void BounceControl(Control control, float bounceTimeIn, float bounceTimeOut, Color color)
	{
		TaskQueue taskQueue = new TaskQueue();
		taskQueue.Add(CommonTasks.Combine(new Func<double, bool>[2]
		{
			CommonTasks.Scale(control, new Vector2(1f, 1f), new Vector2(1.5f, 1.5f), bounceTimeIn),
			CommonTasks.FadeColor(control, Colors.White, color, bounceTimeIn)
		}));
		taskQueue.Add(CommonTasks.Combine(new Func<double, bool>[2]
		{
			CommonTasks.Scale(control, new Vector2(1.5f, 1.5f), new Vector2(1f, 1f), bounceTimeOut),
			CommonTasks.FadeColor(control, color, Colors.White, bounceTimeOut)
		}));
	}

	private void BounceBiomeMarker(BiomeMarkerControl biomeMarkerControl)
	{
		biomeMarkerControl.HasBounced = true;
		biomeMarkerControl.IconColor.Visible = true;
		biomeMarkerControl.IconGray.Visible = false;
		BounceControl(biomeMarkerControl, 0.1f, 0.4f, Colors.White);
		if (PlayAudio)
		{
			FlagpoleSound.Play();
		}
	}

	public override void _Draw()
	{
		base._Draw();
		float num = 0f;
		foreach (KeyValuePair<Player, List<List<(Vector4, bool)>>> playerPosition in _playerPositions)
		{
			Vector2 vector = Vector2.Zero;
			float b = 0f;
			bool flag = false;
			foreach (List<(Vector4, bool)> item3 in playerPosition.Value)
			{
				if (item3.Count == 0)
				{
					continue;
				}
				_line.Clear();
				Vector2 item = ConvertPlayerPositionToCanvasPosition(new Vector3(item3[0].Item1.X, item3[0].Item1.Y, item3[0].Item1.Z));
				_line.Add(item);
				bool flag2 = false;
				for (int i = 1; i < item3.Count; i++)
				{
					Vector4 item2 = item3[i].Item1;
					if (item2.W > _targetTime)
					{
						if (flag2)
						{
							float num2 = item2.W - item3[i - 1].Item1.W;
							float num3 = _targetTime - item3[i - 1].Item1.W;
							Vector4 vector2 = item3[i - 1].Item1.Lerp(item2, num3 / num2);
							vector = ConvertPlayerPositionToCanvasPosition(new Vector3(vector2.X, vector2.Y, vector2.Z));
							b = 0f - vector2.Y;
						}
						break;
					}
					Vector2 vector3 = ConvertPlayerPositionToCanvasPosition(new Vector3(item2.X, item2.Y, item2.Z));
					bool flag3 = false;
					if (_line.Count > 0)
					{
						List<Vector2> line = _line;
						if (line[line.Count - 1].DistanceSquaredTo(vector3) < 0.25f)
						{
							flag3 = true;
						}
					}
					if (!flag3)
					{
						_line.Add(vector3);
					}
					vector = vector3;
					b = 0f - item2.Y;
					flag = true;
					flag2 = true;
				}
				if (_line.Count > 1)
				{
					Span<Vector2> span = GetLineBuffer(_line).AsSpan(0, _line.Count);
					DrawPolyline(span, new Color(0f, 0f, 0f), 8f, antialiased: true);
					DrawPolyline(span, playerPosition.Key.GetColor(), 4f, antialiased: true);
				}
			}
			num = Mathf.Max(num, b);
			OnDepthChanged?.Invoke(num);
			if (flag && _playerFaces.ContainsKey(playerPosition.Key))
			{
				_playerFaces[playerPosition.Key].Position = vector - _playerFaces[playerPosition.Key].PivotOffset;
			}
			foreach (KeyValuePair<Player, Control> playerFace in _playerFaces)
			{
				foreach (KeyValuePair<BiomeDepthMapping, BiomeMarkerControl> biomeMarker in _biomeMarkers)
				{
					if (!biomeMarker.Value.HasBounced)
					{
						float num4 = 0f;
						num4 = ((!biomeMarker.Value.IsYarnBall) ? biomeMarker.Value.Position.DistanceSquaredTo(playerFace.Value.Position) : ((biomeMarker.Value.Position.Y - playerFace.Value.Position.Y) * (biomeMarker.Value.Position.Y - playerFace.Value.Position.Y)));
						if (num4 < DistanceToBiomeMarker * DistanceToBiomeMarker)
						{
							BounceBiomeMarker(biomeMarker.Value);
						}
					}
				}
			}
		}
		ScrollTargetWindow.Position = ConvertPlayerPositionToCanvasPositionWithOffset(ScrollTargetWindow.Position.X, num, 0f - ScrollTargetWindow.PivotOffset.Y);
		DepthMeterControl.Position = ConvertPlayerPositionToCanvasPositionWithOffset(DepthMeterControl.Position.X, num, 0f - DepthMeterControl.PivotOffset.Y);
		DepthBarControl.Size = new Vector2(DepthBarControl.Size.X, num * DepthToPixel + GrassTexture.Size.Y);
		int value = Helper.ConvertMetersToUserUnits(num);
		if (SettingsManager.Current.General.UseMetricUnits)
		{
			DepthText.Text = $"{value}m";
		}
		else
		{
			DepthText.Text = $"{value}ft";
		}
		ScrollContainer.EnsureControlVisible(ScrollTargetWindow);
	}

	private Vector2 ConvertPlayerPositionToCanvasPositionWithOffset(float x, float depth, float yOffset)
	{
		Vector2 result = new Vector2(x, depth * DepthToPixel);
		result.Y += GrassTexture.Size.Y;
		if (_endBiomeDepthInPixels != -1 && result.Y > (float)_endBiomeDepthInPixels)
		{
			result.Y = (result.Y - (float)_endBiomeDepthInPixels) * EndBiomeDepthScale + (float)_endBiomeDepthInPixels;
		}
		result.Y += yOffset;
		return result;
	}

	private Vector2 ConvertPlayerPositionToCanvasPosition(Vector3 pos)
	{
		Vector2 result = new Vector2(pos.Z, 0f - pos.Y) * DepthToPixel;
		result.X += base.Size.X / 2f;
		result.Y += GrassTexture.Size.Y;
		if (_endBiomeDepthInPixels != -1 && result.Y > (float)_endBiomeDepthInPixels)
		{
			result.Y = (result.Y - (float)_endBiomeDepthInPixels) * EndBiomeDepthScale + (float)_endBiomeDepthInPixels;
		}
		return result;
	}

	private Vector2[] GetLineBuffer(List<Vector2> line)
	{
		if (_lineBuffer.Length < line.Count)
		{
			_lineBuffer = new Vector2[line.Count];
		}
		line.CopyTo(_lineBuffer, 0);
		return _lineBuffer;
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<MethodInfo> GetGodotMethodList()
	{
		return new List<MethodInfo>(16)
		{
			new MethodInfo(MethodName._EnterTree, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.Reset, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ClearBiomeBackgrounds, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ClearBiomeMarkers, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ClearPlayerFaces, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetupBiomeMarkers, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetupPlayerFaces, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.SetupBiomeBackgrounds, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.GetTimeScaleForTime, new PropertyInfo(Variant.Type.Float, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "time", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName._Process, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "delta", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.CheckForDeathMarkers, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "oldTargetTime", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "targetTime", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.BounceControl, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "control", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false),
				new PropertyInfo(Variant.Type.Float, "bounceTimeIn", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "bounceTimeOut", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Color, "color", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.BounceBiomeMarker, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Object, "biomeMarkerControl", PropertyHint.None, "", PropertyUsageFlags.Default, new StringName("Control"), exported: false)
			}, null),
			new MethodInfo(MethodName._Draw, new PropertyInfo(Variant.Type.Nil, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, null, null),
			new MethodInfo(MethodName.ConvertPlayerPositionToCanvasPositionWithOffset, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Float, "x", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "depth", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false),
				new PropertyInfo(Variant.Type.Float, "yOffset", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null),
			new MethodInfo(MethodName.ConvertPlayerPositionToCanvasPosition, new PropertyInfo(Variant.Type.Vector2, "", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false), MethodFlags.Normal, new List<PropertyInfo>
			{
				new PropertyInfo(Variant.Type.Vector3, "pos", PropertyHint.None, "", PropertyUsageFlags.Default, exported: false)
			}, null)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
	{
		if (method == MethodName._EnterTree && args.Count == 0)
		{
			_EnterTree();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.Reset && args.Count == 0)
		{
			Reset();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ClearBiomeBackgrounds && args.Count == 0)
		{
			ClearBiomeBackgrounds();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ClearBiomeMarkers && args.Count == 0)
		{
			ClearBiomeMarkers();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ClearPlayerFaces && args.Count == 0)
		{
			ClearPlayerFaces();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetupBiomeMarkers && args.Count == 0)
		{
			SetupBiomeMarkers();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetupPlayerFaces && args.Count == 0)
		{
			SetupPlayerFaces();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.SetupBiomeBackgrounds && args.Count == 0)
		{
			SetupBiomeBackgrounds();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.GetTimeScaleForTime && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<float>(GetTimeScaleForTime(VariantUtils.ConvertTo<float>(in args[0])));
			return true;
		}
		if (method == MethodName._Process && args.Count == 1)
		{
			_Process(VariantUtils.ConvertTo<double>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.CheckForDeathMarkers && args.Count == 2)
		{
			CheckForDeathMarkers(VariantUtils.ConvertTo<float>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.BounceControl && args.Count == 4)
		{
			BounceControl(VariantUtils.ConvertTo<Control>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]), VariantUtils.ConvertTo<float>(in args[2]), VariantUtils.ConvertTo<Color>(in args[3]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.BounceBiomeMarker && args.Count == 1)
		{
			BounceBiomeMarker(VariantUtils.ConvertTo<BiomeMarkerControl>(in args[0]));
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName._Draw && args.Count == 0)
		{
			_Draw();
			ret = default(godot_variant);
			return true;
		}
		if (method == MethodName.ConvertPlayerPositionToCanvasPositionWithOffset && args.Count == 3)
		{
			ret = VariantUtils.CreateFrom<Vector2>(ConvertPlayerPositionToCanvasPositionWithOffset(VariantUtils.ConvertTo<float>(in args[0]), VariantUtils.ConvertTo<float>(in args[1]), VariantUtils.ConvertTo<float>(in args[2])));
			return true;
		}
		if (method == MethodName.ConvertPlayerPositionToCanvasPosition && args.Count == 1)
		{
			ret = VariantUtils.CreateFrom<Vector2>(ConvertPlayerPositionToCanvasPosition(VariantUtils.ConvertTo<Vector3>(in args[0])));
			return true;
		}
		return base.InvokeGodotClassMethod(in method, args, out ret);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool HasGodotClassMethod(in godot_string_name method)
	{
		if (method == MethodName._EnterTree)
		{
			return true;
		}
		if (method == MethodName.Reset)
		{
			return true;
		}
		if (method == MethodName.ClearBiomeBackgrounds)
		{
			return true;
		}
		if (method == MethodName.ClearBiomeMarkers)
		{
			return true;
		}
		if (method == MethodName.ClearPlayerFaces)
		{
			return true;
		}
		if (method == MethodName.SetupBiomeMarkers)
		{
			return true;
		}
		if (method == MethodName.SetupPlayerFaces)
		{
			return true;
		}
		if (method == MethodName.SetupBiomeBackgrounds)
		{
			return true;
		}
		if (method == MethodName.GetTimeScaleForTime)
		{
			return true;
		}
		if (method == MethodName._Process)
		{
			return true;
		}
		if (method == MethodName.CheckForDeathMarkers)
		{
			return true;
		}
		if (method == MethodName.BounceControl)
		{
			return true;
		}
		if (method == MethodName.BounceBiomeMarker)
		{
			return true;
		}
		if (method == MethodName._Draw)
		{
			return true;
		}
		if (method == MethodName.ConvertPlayerPositionToCanvasPositionWithOffset)
		{
			return true;
		}
		if (method == MethodName.ConvertPlayerPositionToCanvasPosition)
		{
			return true;
		}
		return base.HasGodotClassMethod(in method);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
	{
		if (name == PropertyName.DepthToPixel)
		{
			DepthToPixel = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DurationToDraw)
		{
			DurationToDraw = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.PlayAudio)
		{
			PlayAudio = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.LoadSampleData)
		{
			LoadSampleData = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName.BiomeBackgroundParent)
		{
			BiomeBackgroundParent = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.ScrollContainer)
		{
			ScrollContainer = VariantUtils.ConvertTo<ScrollContainer>(in value);
			return true;
		}
		if (name == PropertyName.ScrollTargetWindow)
		{
			ScrollTargetWindow = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.ScrollContent)
		{
			ScrollContent = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.DepthText)
		{
			DepthText = VariantUtils.ConvertTo<Label>(in value);
			return true;
		}
		if (name == PropertyName.DepthMeterControl)
		{
			DepthMeterControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.PlayerFaceScene)
		{
			PlayerFaceScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.DeathMarkerScene)
		{
			DeathMarkerScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.BiomeMarkerScene)
		{
			BiomeMarkerScene = VariantUtils.ConvertTo<PackedScene>(in value);
			return true;
		}
		if (name == PropertyName.GrassTexture)
		{
			GrassTexture = VariantUtils.ConvertTo<TextureRect>(in value);
			return true;
		}
		if (name == PropertyName.DeathSlowDownTimespanBefore)
		{
			DeathSlowDownTimespanBefore = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DeathSlowDownTimespanAfter)
		{
			DeathSlowDownTimespanAfter = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.DeathSound)
		{
			DeathSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.FlagpoleSound)
		{
			FlagpoleSound = VariantUtils.ConvertTo<AudioClip>(in value);
			return true;
		}
		if (name == PropertyName.SlowdownCurve)
		{
			SlowdownCurve = VariantUtils.ConvertTo<Curve>(in value);
			return true;
		}
		if (name == PropertyName.DistanceToBiomeMarker)
		{
			DistanceToBiomeMarker = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName.StartBiomeMarker)
		{
			StartBiomeMarker = VariantUtils.ConvertTo<BiomeMarkerControl>(in value);
			return true;
		}
		if (name == PropertyName.DepthBarControl)
		{
			DepthBarControl = VariantUtils.ConvertTo<Control>(in value);
			return true;
		}
		if (name == PropertyName.EndBiomeConfig)
		{
			EndBiomeConfig = VariantUtils.ConvertTo<BiomeConfig>(in value);
			return true;
		}
		if (name == PropertyName.EndBiomeDepthScale)
		{
			EndBiomeDepthScale = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._isActive)
		{
			_isActive = VariantUtils.ConvertTo<bool>(in value);
			return true;
		}
		if (name == PropertyName._currentTime)
		{
			_currentTime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._targetTime)
		{
			_targetTime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._maxTime)
		{
			_maxTime = VariantUtils.ConvertTo<float>(in value);
			return true;
		}
		if (name == PropertyName._endBiomeDepthInPixels)
		{
			_endBiomeDepthInPixels = VariantUtils.ConvertTo<int>(in value);
			return true;
		}
		if (name == PropertyName._lineBuffer)
		{
			_lineBuffer = VariantUtils.ConvertTo<Vector2[]>(in value);
			return true;
		}
		return base.SetGodotClassPropertyValue(in name, in value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
	{
		if (name == PropertyName.DepthToPixel)
		{
			value = VariantUtils.CreateFrom(in DepthToPixel);
			return true;
		}
		if (name == PropertyName.DurationToDraw)
		{
			value = VariantUtils.CreateFrom(in DurationToDraw);
			return true;
		}
		if (name == PropertyName.PlayAudio)
		{
			value = VariantUtils.CreateFrom(in PlayAudio);
			return true;
		}
		if (name == PropertyName.LoadSampleData)
		{
			value = VariantUtils.CreateFrom(in LoadSampleData);
			return true;
		}
		if (name == PropertyName.BiomeBackgroundParent)
		{
			value = VariantUtils.CreateFrom(in BiomeBackgroundParent);
			return true;
		}
		if (name == PropertyName.ScrollContainer)
		{
			value = VariantUtils.CreateFrom(in ScrollContainer);
			return true;
		}
		if (name == PropertyName.ScrollTargetWindow)
		{
			value = VariantUtils.CreateFrom(in ScrollTargetWindow);
			return true;
		}
		if (name == PropertyName.ScrollContent)
		{
			value = VariantUtils.CreateFrom(in ScrollContent);
			return true;
		}
		if (name == PropertyName.DepthText)
		{
			value = VariantUtils.CreateFrom(in DepthText);
			return true;
		}
		if (name == PropertyName.DepthMeterControl)
		{
			value = VariantUtils.CreateFrom(in DepthMeterControl);
			return true;
		}
		if (name == PropertyName.PlayerFaceScene)
		{
			value = VariantUtils.CreateFrom(in PlayerFaceScene);
			return true;
		}
		if (name == PropertyName.DeathMarkerScene)
		{
			value = VariantUtils.CreateFrom(in DeathMarkerScene);
			return true;
		}
		if (name == PropertyName.BiomeMarkerScene)
		{
			value = VariantUtils.CreateFrom(in BiomeMarkerScene);
			return true;
		}
		if (name == PropertyName.GrassTexture)
		{
			value = VariantUtils.CreateFrom(in GrassTexture);
			return true;
		}
		if (name == PropertyName.DeathSlowDownTimespanBefore)
		{
			value = VariantUtils.CreateFrom(in DeathSlowDownTimespanBefore);
			return true;
		}
		if (name == PropertyName.DeathSlowDownTimespanAfter)
		{
			value = VariantUtils.CreateFrom(in DeathSlowDownTimespanAfter);
			return true;
		}
		if (name == PropertyName.DeathSound)
		{
			value = VariantUtils.CreateFrom(in DeathSound);
			return true;
		}
		if (name == PropertyName.FlagpoleSound)
		{
			value = VariantUtils.CreateFrom(in FlagpoleSound);
			return true;
		}
		if (name == PropertyName.SlowdownCurve)
		{
			value = VariantUtils.CreateFrom(in SlowdownCurve);
			return true;
		}
		if (name == PropertyName.DistanceToBiomeMarker)
		{
			value = VariantUtils.CreateFrom(in DistanceToBiomeMarker);
			return true;
		}
		if (name == PropertyName.StartBiomeMarker)
		{
			value = VariantUtils.CreateFrom(in StartBiomeMarker);
			return true;
		}
		if (name == PropertyName.DepthBarControl)
		{
			value = VariantUtils.CreateFrom(in DepthBarControl);
			return true;
		}
		if (name == PropertyName.EndBiomeConfig)
		{
			value = VariantUtils.CreateFrom(in EndBiomeConfig);
			return true;
		}
		if (name == PropertyName.EndBiomeDepthScale)
		{
			value = VariantUtils.CreateFrom(in EndBiomeDepthScale);
			return true;
		}
		if (name == PropertyName._isActive)
		{
			value = VariantUtils.CreateFrom(in _isActive);
			return true;
		}
		if (name == PropertyName._currentTime)
		{
			value = VariantUtils.CreateFrom(in _currentTime);
			return true;
		}
		if (name == PropertyName._targetTime)
		{
			value = VariantUtils.CreateFrom(in _targetTime);
			return true;
		}
		if (name == PropertyName._maxTime)
		{
			value = VariantUtils.CreateFrom(in _maxTime);
			return true;
		}
		if (name == PropertyName._endBiomeDepthInPixels)
		{
			value = VariantUtils.CreateFrom(in _endBiomeDepthInPixels);
			return true;
		}
		if (name == PropertyName._lineBuffer)
		{
			value = VariantUtils.CreateFrom(in _lineBuffer);
			return true;
		}
		return base.GetGodotClassPropertyValue(in name, out value);
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	internal static List<PropertyInfo> GetGodotPropertyList()
	{
		return new List<PropertyInfo>
		{
			new PropertyInfo(Variant.Type.Float, PropertyName.DepthToPixel, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DurationToDraw, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.PlayAudio, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName.LoadSampleData, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BiomeBackgroundParent, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ScrollContainer, PropertyHint.NodeType, "ScrollContainer", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ScrollTargetWindow, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.ScrollContent, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DepthText, PropertyHint.NodeType, "Label", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DepthMeterControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.PlayerFaceScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DeathMarkerScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.BiomeMarkerScene, PropertyHint.ResourceType, "PackedScene", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.GrassTexture, PropertyHint.NodeType, "TextureRect", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DeathSlowDownTimespanBefore, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DeathSlowDownTimespanAfter, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DeathSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.FlagpoleSound, PropertyHint.ResourceType, "AudioClip", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.SlowdownCurve, PropertyHint.ResourceType, "Curve", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.DistanceToBiomeMarker, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.StartBiomeMarker, PropertyHint.NodeType, "BiomeMarkerControl", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.DepthBarControl, PropertyHint.NodeType, "Control", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Object, PropertyName.EndBiomeConfig, PropertyHint.ResourceType, "BiomeConfig", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Float, PropertyName.EndBiomeDepthScale, PropertyHint.None, "", PropertyUsageFlags.Default | PropertyUsageFlags.ScriptVariable, exported: true),
			new PropertyInfo(Variant.Type.Bool, PropertyName._isActive, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._currentTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._targetTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Float, PropertyName._maxTime, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.Int, PropertyName._endBiomeDepthInPixels, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false),
			new PropertyInfo(Variant.Type.PackedVector2Array, PropertyName._lineBuffer, PropertyHint.None, "", PropertyUsageFlags.ScriptVariable, exported: false)
		};
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void SaveGodotObjectData(GodotSerializationInfo info)
	{
		base.SaveGodotObjectData(info);
		info.AddProperty(PropertyName.DepthToPixel, Variant.From(in DepthToPixel));
		info.AddProperty(PropertyName.DurationToDraw, Variant.From(in DurationToDraw));
		info.AddProperty(PropertyName.PlayAudio, Variant.From(in PlayAudio));
		info.AddProperty(PropertyName.LoadSampleData, Variant.From(in LoadSampleData));
		info.AddProperty(PropertyName.BiomeBackgroundParent, Variant.From(in BiomeBackgroundParent));
		info.AddProperty(PropertyName.ScrollContainer, Variant.From(in ScrollContainer));
		info.AddProperty(PropertyName.ScrollTargetWindow, Variant.From(in ScrollTargetWindow));
		info.AddProperty(PropertyName.ScrollContent, Variant.From(in ScrollContent));
		info.AddProperty(PropertyName.DepthText, Variant.From(in DepthText));
		info.AddProperty(PropertyName.DepthMeterControl, Variant.From(in DepthMeterControl));
		info.AddProperty(PropertyName.PlayerFaceScene, Variant.From(in PlayerFaceScene));
		info.AddProperty(PropertyName.DeathMarkerScene, Variant.From(in DeathMarkerScene));
		info.AddProperty(PropertyName.BiomeMarkerScene, Variant.From(in BiomeMarkerScene));
		info.AddProperty(PropertyName.GrassTexture, Variant.From(in GrassTexture));
		info.AddProperty(PropertyName.DeathSlowDownTimespanBefore, Variant.From(in DeathSlowDownTimespanBefore));
		info.AddProperty(PropertyName.DeathSlowDownTimespanAfter, Variant.From(in DeathSlowDownTimespanAfter));
		info.AddProperty(PropertyName.DeathSound, Variant.From(in DeathSound));
		info.AddProperty(PropertyName.FlagpoleSound, Variant.From(in FlagpoleSound));
		info.AddProperty(PropertyName.SlowdownCurve, Variant.From(in SlowdownCurve));
		info.AddProperty(PropertyName.DistanceToBiomeMarker, Variant.From(in DistanceToBiomeMarker));
		info.AddProperty(PropertyName.StartBiomeMarker, Variant.From(in StartBiomeMarker));
		info.AddProperty(PropertyName.DepthBarControl, Variant.From(in DepthBarControl));
		info.AddProperty(PropertyName.EndBiomeConfig, Variant.From(in EndBiomeConfig));
		info.AddProperty(PropertyName.EndBiomeDepthScale, Variant.From(in EndBiomeDepthScale));
		info.AddProperty(PropertyName._isActive, Variant.From(in _isActive));
		info.AddProperty(PropertyName._currentTime, Variant.From(in _currentTime));
		info.AddProperty(PropertyName._targetTime, Variant.From(in _targetTime));
		info.AddProperty(PropertyName._maxTime, Variant.From(in _maxTime));
		info.AddProperty(PropertyName._endBiomeDepthInPixels, Variant.From(in _endBiomeDepthInPixels));
		info.AddProperty(PropertyName._lineBuffer, Variant.From(in _lineBuffer));
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	protected override void RestoreGodotObjectData(GodotSerializationInfo info)
	{
		base.RestoreGodotObjectData(info);
		if (info.TryGetProperty(PropertyName.DepthToPixel, out var value))
		{
			DepthToPixel = value.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DurationToDraw, out var value2))
		{
			DurationToDraw = value2.As<float>();
		}
		if (info.TryGetProperty(PropertyName.PlayAudio, out var value3))
		{
			PlayAudio = value3.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.LoadSampleData, out var value4))
		{
			LoadSampleData = value4.As<bool>();
		}
		if (info.TryGetProperty(PropertyName.BiomeBackgroundParent, out var value5))
		{
			BiomeBackgroundParent = value5.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.ScrollContainer, out var value6))
		{
			ScrollContainer = value6.As<ScrollContainer>();
		}
		if (info.TryGetProperty(PropertyName.ScrollTargetWindow, out var value7))
		{
			ScrollTargetWindow = value7.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.ScrollContent, out var value8))
		{
			ScrollContent = value8.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.DepthText, out var value9))
		{
			DepthText = value9.As<Label>();
		}
		if (info.TryGetProperty(PropertyName.DepthMeterControl, out var value10))
		{
			DepthMeterControl = value10.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.PlayerFaceScene, out var value11))
		{
			PlayerFaceScene = value11.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.DeathMarkerScene, out var value12))
		{
			DeathMarkerScene = value12.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.BiomeMarkerScene, out var value13))
		{
			BiomeMarkerScene = value13.As<PackedScene>();
		}
		if (info.TryGetProperty(PropertyName.GrassTexture, out var value14))
		{
			GrassTexture = value14.As<TextureRect>();
		}
		if (info.TryGetProperty(PropertyName.DeathSlowDownTimespanBefore, out var value15))
		{
			DeathSlowDownTimespanBefore = value15.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DeathSlowDownTimespanAfter, out var value16))
		{
			DeathSlowDownTimespanAfter = value16.As<float>();
		}
		if (info.TryGetProperty(PropertyName.DeathSound, out var value17))
		{
			DeathSound = value17.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.FlagpoleSound, out var value18))
		{
			FlagpoleSound = value18.As<AudioClip>();
		}
		if (info.TryGetProperty(PropertyName.SlowdownCurve, out var value19))
		{
			SlowdownCurve = value19.As<Curve>();
		}
		if (info.TryGetProperty(PropertyName.DistanceToBiomeMarker, out var value20))
		{
			DistanceToBiomeMarker = value20.As<float>();
		}
		if (info.TryGetProperty(PropertyName.StartBiomeMarker, out var value21))
		{
			StartBiomeMarker = value21.As<BiomeMarkerControl>();
		}
		if (info.TryGetProperty(PropertyName.DepthBarControl, out var value22))
		{
			DepthBarControl = value22.As<Control>();
		}
		if (info.TryGetProperty(PropertyName.EndBiomeConfig, out var value23))
		{
			EndBiomeConfig = value23.As<BiomeConfig>();
		}
		if (info.TryGetProperty(PropertyName.EndBiomeDepthScale, out var value24))
		{
			EndBiomeDepthScale = value24.As<float>();
		}
		if (info.TryGetProperty(PropertyName._isActive, out var value25))
		{
			_isActive = value25.As<bool>();
		}
		if (info.TryGetProperty(PropertyName._currentTime, out var value26))
		{
			_currentTime = value26.As<float>();
		}
		if (info.TryGetProperty(PropertyName._targetTime, out var value27))
		{
			_targetTime = value27.As<float>();
		}
		if (info.TryGetProperty(PropertyName._maxTime, out var value28))
		{
			_maxTime = value28.As<float>();
		}
		if (info.TryGetProperty(PropertyName._endBiomeDepthInPixels, out var value29))
		{
			_endBiomeDepthInPixels = value29.As<int>();
		}
		if (info.TryGetProperty(PropertyName._lineBuffer, out var value30))
		{
			_lineBuffer = value30.As<Vector2[]>();
		}
	}
}
