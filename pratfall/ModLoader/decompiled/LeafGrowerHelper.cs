using System.Collections.Generic;
using Godot;

public static class LeafGrowerHelper
{
	public static void GrowLeafs(Vector3 pos, Vector3 normal, Mesh[] meshes, Vector2I amountRange, float radius, float lerpDuration, Curve leafScaleCurve, ref List<(Mesh, Vector3, int)> spawnedLeafs, ref PlayerMonitorComponent playerMonitor, float leafBaseScale = 1f)
	{
		int num = GD.RandRange(amountRange.X, amountRange.Y);
		for (int i = 0; i < num; i++)
		{
			Mesh mesh = meshes[GD.Randi() % meshes.Length];
			Transform3D transform = Transform3D.Identity;
			float angle = GD.RandRange(0, 360);
			Vector3 leafPosition = new Basis(normal, angle) * normal.Cross(Vector3.Up).Normalized() * radius;
			transform.Origin = pos + leafPosition;
			transform = transform.LookingAtSafe(pos + leafPosition + normal, leafPosition);
			transform = transform.Scaled(Vector3.Zero);
			if (!InstanceDrawManager.Instance.IsValid())
			{
				continue;
			}
			int index = ProceduralCaveComponent.Instance.VoxelField.RegisterInstancedMeshOnChunk(pos, mesh, transform, despawnOnChunkUnload: false);
			LerpJob.Create(delegate(LerpJob j, float p)
			{
				if (InstanceDrawManager.Instance.IsValid())
				{
					transform = Transform3D.Identity;
					transform.Origin = pos + leafPosition;
					transform = transform.LookingAtSafe(pos + leafPosition + normal, leafPosition);
					transform = transform.ScaledLocal(leafScaleCurve.Sample(p) * Vector3.One * leafBaseScale);
					InstanceDrawManager.Instance.UpdateInstance(mesh, index, transform);
				}
			}, delegate
			{
			}, lerpDuration);
			spawnedLeafs.Add((mesh, pos + leafPosition, index));
		}
		List<(Mesh, Vector3, int)> spawnedLeafRef = spawnedLeafs;
		if (playerMonitor.IsValid())
		{
			return;
		}
		playerMonitor = PlayerMonitorComponent.SpawnMonitor(pos, delegate
		{
			foreach (var item in spawnedLeafRef)
			{
				ProceduralCaveComponent.Instance.VoxelField.UnregisterInstancedMeshOnChunk(item.Item2, item.Item3, item.Item1);
			}
			spawnedLeafRef.Clear();
		});
	}
}
