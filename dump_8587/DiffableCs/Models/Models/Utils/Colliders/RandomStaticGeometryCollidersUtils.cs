namespace Models.Utils.Colliders;

public static class RandomStaticGeometryCollidersUtils
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public Random random; //Field offset: 0x10
		public bool forceMaxColliders; //Field offset: 0x18
		public PhysicsSceneModel physicsSceneModel; //Field offset: 0x20

		public <>c__DisplayClass0_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_1
	{
		public RandomStaticGeometryGroupDescription group; //Field offset: 0x10
		public <>c__DisplayClass0_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass0_1() { }

		internal void <CreateCollidersWithInitSteps>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public RandomStaticGeometryGroupItemDescription[] groupItems; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal int <GetGroupItemIndex>b__0(int index) { }

	}


	public static void CreateColliders(LocationRandomStaticGeometryDescription locationRandomStaticGeometryDescription, PhysicsSceneModel physicsSceneModel, Random random, bool forceMaxColliders) { }

	public static void CreateColliders(LocationRandomStaticGeometryDescription locationRandomStaticGeometryDescription, PhysicsSceneModel physicsSceneModel, Random random, bool forceMaxColliders, Int32[] groupItemIndices) { }

	public static void CreateCollidersWithInitSteps(InitStepsModel initStepsModel, int groupScore, LocationRandomStaticGeometryDescription locationRandomStaticGeometryDescription, PhysicsSceneModel physicsSceneModel, Random random, bool forceMaxColliders) { }

	private static void CreateGroupItemColliders(PhysicsSceneModel physicsSceneModel, RandomStaticGeometryGroupItemDescription groupItemDescription) { }

	private static int GetGroupItemCollidersCount(RandomStaticGeometryGroupItemDescription groupItemDescription) { }

	private static int GetGroupItemIndex(RandomStaticGeometryGroupDescription groupDescription, Random random, bool forceMaxColliders) { }

	private static int GetGroupItemIndexWithMaxColliders(RandomStaticGeometryGroupItemDescription[] groupItems) { }

}

