namespace Models.MathUtils;

[Extension]
public static class AABBBinarySerializer
{

	[Extension]
	public static bool TryReadAABB(IBinaryReadStream stream0, out AABB value0) { }

	[Extension]
	public static void WriteAABB(IBinaryWriteStream stream0, AABB value) { }

}

