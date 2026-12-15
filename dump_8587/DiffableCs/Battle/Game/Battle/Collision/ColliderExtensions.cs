namespace Game.Battle.Collision;

[Extension]
public static class ColliderExtensions
{
	private const float _eps = 0,001; //Field offset: 0x0

	[Extension]
	public static bool IsInsideCollider(Collider collider, Vector3 point) { }

	[Extension]
	public static bool IsPlayerInsideVisionObstacle(Collider collider, Vector3 playerPosition) { }

}

