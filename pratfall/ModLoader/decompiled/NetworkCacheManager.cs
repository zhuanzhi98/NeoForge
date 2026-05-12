using System;
using System.Collections.Generic;
using Godot;

public class NetworkCacheManager
{
	private readonly ByteBufferReader _reader = new ByteBufferReader(0);

	private readonly List<NetworkVarCacheData> _varData = new List<NetworkVarCacheData>(256);

	public static TrackedArrayPool<byte> ArrayPool { get; } = new TrackedArrayPool<byte>();

	public void Cleanup()
	{
		_reader.SeekZero();
		ClearCache();
	}

	public void ApplyData()
	{
		int count = _varData.Count;
		if (count == 0)
		{
			return;
		}
		for (int num = count - 1; num >= 0; num--)
		{
			NetworkVarCacheData networkVarCacheData = _varData[num];
			NetworkVarBase networkVar = Network.ComponentManager.GetNetworkVar(networkVarCacheData.NetworkId, networkVarCacheData.Index);
			if (networkVar == null)
			{
				if (Time.GetTicksMsec() - networkVarCacheData.Time >= Network.Config.MaxNetVarCacheAgeInMs && Network.Config.RemoveOutdatedNetVarsFromCache)
				{
					RemoveDataAtIndex(num);
				}
			}
			else
			{
				try
				{
					_reader.SeekZero();
					_reader.Replace(networkVarCacheData.Data);
					networkVar.Deserialize(_reader);
					Network.ComponentManager.UpdateNetworkVarUpdateId(networkVar);
					networkVar.ApplyData();
				}
				catch
				{
				}
				RemoveDataAtIndex(num);
			}
		}
	}

	public void AddNetworkVarDataToCache(NetworkId networkId, byte index, ReadOnlyMemory<byte> data)
	{
		RemoveNetworkVarDataFromCache(networkId, index);
		byte[] array = ArrayPool.Rent(data.Length);
		data.CopyTo(array);
		NetworkVarCacheData item = new NetworkVarCacheData
		{
			NetworkId = networkId,
			Index = index,
			Data = array,
			Time = Time.GetTicksMsec()
		};
		_varData.Add(item);
	}

	private void RemoveDataAtIndex(int index)
	{
		NetworkVarCacheData networkVarCacheData = _varData[index];
		_varData.RemoveAt(index);
		ArrayPool.Return(networkVarCacheData.Data);
	}

	private void RemoveNetworkVarDataFromCache(NetworkId networkId, byte index)
	{
		for (int num = _varData.Count - 1; num >= 0; num--)
		{
			NetworkVarCacheData networkVarCacheData = _varData[num];
			if (networkVarCacheData.NetworkId.Id == networkId.Id && networkVarCacheData.Index == index)
			{
				RemoveDataAtIndex(num);
			}
		}
	}

	private void ClearCache()
	{
		for (int num = _varData.Count - 1; num >= 0; num--)
		{
			RemoveDataAtIndex(num);
		}
	}

	public void ClearCache(NetworkId networkId)
	{
		for (int num = _varData.Count - 1; num >= 0; num--)
		{
			if (_varData[num].NetworkId.Id == networkId.Id)
			{
				RemoveDataAtIndex(num);
			}
		}
	}

	public List<NetworkVarCacheData> GetNetworkVarDataCache()
	{
		return _varData;
	}
}
