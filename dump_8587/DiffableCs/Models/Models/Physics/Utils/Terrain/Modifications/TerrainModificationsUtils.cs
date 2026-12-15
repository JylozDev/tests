namespace Models.Physics.Utils.Terrain.Modifications;

public static class TerrainModificationsUtils
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Byte, Byte> <>9__0_0; //Field offset: 0x8
		public static Func<Byte, Byte> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal byte <CarveHole>b__0_0(byte _) { }

		internal byte <ClearArea>b__1_0(byte staticSurfaceType) { }

	}


	[Conditional("DEVELOP")]
	private static void AssertModifyTerrainSurfaceTypeArgs(PhysicsSceneModel physicsSceneModel, PhysicsBodyId terrainBodyId, float positionX, float positionZ, float basisXX, float basisXZ, float basisZX, float basisZZ, float sizeX, float sizeZ) { }

	public static void CarveHole(PhysicsSceneModel physicsSceneModel, float positionX, float positionZ, float basisXX, float basisXZ, float basisZX, float basisZZ, float sizeX, float sizeZ) { }

	public static void ClearArea(PhysicsSceneModel physicsSceneModel, float positionX, float positionZ, float basisXX, float basisXZ, float basisZX, float basisZZ, float sizeX, float sizeZ) { }

	private static void ModifyTerrainSurfaceType(PhysicsSceneModel physicsSceneModel, PhysicsBodyId terrainBodyId, float positionX, float positionZ, float basisXX, float basisXZ, float basisZX, float basisZZ, float sizeX, float sizeZ, Func<Byte, Byte> calculateSurfaceTypeForPoint) { }

}

