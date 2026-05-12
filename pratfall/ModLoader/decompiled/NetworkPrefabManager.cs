#define DEBUG
using System;
using Godot;
using Godot.Collections;

public class NetworkPrefabManager
{
	public static readonly StringName NetworkPrefabsConfigPath = new StringName("res://data/network/network_prefabs.tres");

	private bool _isPreloading;

	private NetworkPrefabsConfig _config;

	public bool IsPreloadComplete
	{
		get
		{
			if (!_isPreloading)
			{
				return _config.IsValid();
			}
			return false;
		}
	}

	public void PreloadData(bool prespawnPrefabs, Action onComplete = null)
	{
		if (_isPreloading || IsPreloadComplete)
		{
			return;
		}
		_isPreloading = true;
		EnsureDataIsLoaded();
		if (prespawnPrefabs)
		{
			PrespawnPrefabs(_config, delegate
			{
				_isPreloading = false;
				onComplete?.Invoke();
			});
		}
		else
		{
			_isPreloading = false;
			onComplete?.Invoke();
		}
	}

	public void EnsureDataIsLoaded()
	{
		if (!_config.IsValid())
		{
			_config = ResourceLoader.Load<NetworkPrefabsConfig>(NetworkPrefabsConfigPath, null, ResourceLoader.CacheMode.Reuse);
			if (!_config.IsValid())
			{
				Log.Error("Failed to load network prefabs config", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\prefabs\\NetworkPrefabManager.cs", 49);
			}
			else
			{
				_config.EnsureResourceNameIsSet();
			}
		}
	}

	public NetworkPrefabsConfigItem GetPrefab(byte index)
	{
		EnsureDataIsLoaded();
		Array<NetworkPrefabsConfigItem> prefabs = _config.Prefabs;
		if (index < prefabs.Count)
		{
			return prefabs[index];
		}
		return null;
	}

	public int GetPrefabIndex(PackedScene packedPrefab)
	{
		if (!packedPrefab.IsValid())
		{
			Log.Error("Invalid prefab", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\prefabs\\NetworkPrefabManager.cs", 69);
			return -1;
		}
		Array<NetworkPrefabsConfigItem> prefabs = _config.Prefabs;
		for (int i = 0; i < prefabs.Count; i++)
		{
			NetworkPrefabsConfigItem networkPrefabsConfigItem = prefabs[i];
			if (networkPrefabsConfigItem.IsValid() && networkPrefabsConfigItem.Prefab == packedPrefab)
			{
				return i;
			}
		}
		Log.Error("Failed to find prefab in prefab config:\n" + packedPrefab.ResourcePath, null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\prefabs\\NetworkPrefabManager.cs", 85);
		return -1;
	}

	public NetworkPrefabInstantiateResult InstantiateNetworkPrefab(byte prefabIndex)
	{
		NetworkPrefabsConfigItem prefab = GetPrefab(prefabIndex);
		if (!prefab.IsValid() || !prefab.Prefab.IsValid())
		{
			Log.Error($"Failed to find prefab with index:\n{prefabIndex}", null, "C:\\Dev\\pratfall\\Project\\addons\\tdd_networking\\prefabs\\NetworkPrefabManager.cs", 95);
			return NetworkPrefabInstantiateResult.Invalid;
		}
		return new NetworkPrefabInstantiateResult
		{
			SpawnedNode = prefab.Prefab.Instantiate(PackedScene.GenEditState.Disabled),
			PrefabName = prefab.Name,
			NetworkComponentChildIndex = prefab.NetworkComponentChildIndex
		};
	}

	private void PrespawnPrefabs(NetworkPrefabsConfig config, Action onComplete = null)
	{
		foreach (NetworkPrefabsConfigItem prefab in config.Prefabs)
		{
			FrameBudgetTaskRunner.AssetLoader.Add(delegate
			{
				if (prefab.IsValid() && prefab.ShouldPreload && prefab.Prefab.IsValid())
				{
					LifecycleHelper.BlockAllNotifications = true;
					try
					{
						Node node = prefab.Prefab.Instantiate(PackedScene.GenEditState.Disabled);
						if (node.IsValid())
						{
							node.Free();
						}
					}
					catch
					{
					}
					LifecycleHelper.BlockAllNotifications = false;
				}
			});
		}
		FrameBudgetTaskRunner.AssetLoader.Add(delegate
		{
			onComplete?.Invoke();
		});
	}
}
