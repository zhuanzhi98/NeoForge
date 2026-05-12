using System;
using Godot;
using Godot.Collections;

public class PhysicsHelper
{
	private static readonly PhysicsRayQueryParameters3D RayQuery = new PhysicsRayQueryParameters3D();

	public static Player GetClosestPlayer(Vector3 target, float minDistance, out float distance, Func<Player, bool> predicate = null)
	{
		Player result = null;
		float num = float.MaxValue;
		foreach (Player item in PlayerManager.Instance.GetAllPlayer())
		{
			if (predicate == null || predicate(item))
			{
				float num2 = (item.GlobalPosition + Vector3.Up * item.PlayerHeight * 0.5f).DistanceTo(target);
				if (num2 < num)
				{
					result = item;
					num = num2;
				}
			}
		}
		if (num <= minDistance)
		{
			distance = num;
			return result;
		}
		distance = -1f;
		return null;
	}

	public static bool IsProperPhysicsCollision(PhysicsContact contact, float velocityThreshold = 0.9f)
	{
		if (!(contact.Velocity.LengthSquared() > velocityThreshold * velocityThreshold))
		{
			return false;
		}
		if (!(contact.Normal.Dot(contact.Velocity.Normalized()) < 0f))
		{
			return false;
		}
		return true;
	}

	public static Basis BasisWithUpVector(Vector3 normal)
	{
		normal = normal.Normalized();
		Vector3 with = Vector3.Forward;
		if (Mathf.Abs(normal.Dot(with)) > 0.99f)
		{
			with = Vector3.Right;
		}
		Vector3 column = normal.Cross(with).Normalized();
		Vector3 column2 = column.Cross(normal).Normalized();
		return new Basis(column, normal, column2).Orthonormalized();
	}

	public static bool RaycastGround(PhysicsDirectSpaceState3D spaceState, Vector3 from, Vector3 to, out Vector3 pos, out Vector3 normal, out Node obj, bool collideEverything = false, bool collidePlayers = false)
	{
		RayQuery.From = from;
		RayQuery.To = to;
		RayQuery.CollisionMask = 5u;
		if (collidePlayers)
		{
			RayQuery.CollisionMask |= 32u;
		}
		if (collideEverything)
		{
			RayQuery.CollisionMask = 557u;
		}
		Dictionary dictionary = spaceState.IntersectRay(RayQuery);
		if (dictionary.Count > 0)
		{
			pos = (Vector3)dictionary[Constants.PositionVariant];
			normal = (Vector3)dictionary[Constants.NormalVariant];
			obj = (Node)(GodotObject)dictionary[Constants.ColliderVariant];
			return true;
		}
		pos = Vector3.Zero;
		normal = Vector3.Zero;
		obj = null;
		return false;
	}
}
