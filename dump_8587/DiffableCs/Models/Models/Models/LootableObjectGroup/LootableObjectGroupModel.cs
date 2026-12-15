namespace Models.Models.LootableObjectGroup;

public class LootableObjectGroupModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal CollidersIdData <.cctor>b__8_0() { }

	}

	private static readonly Pool<CollidersIdData> _collidersIdDataPool; //Field offset: 0x0
	private readonly List<CollidersIdData> _randomLootCollidersIdData; //Field offset: 0x10
	[CompilerGenerated]
	private readonly LocationLootableObjectGroupDescription <Description>k__BackingField; //Field offset: 0x18

	public LocationLootableObjectGroupDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static LootableObjectGroupModel() { }

	public LootableObjectGroupModel(LocationLootableObjectGroupDescription description) { }

	public void DestroyRandomLootObjects(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

	[CompilerGenerated]
	public LocationLootableObjectGroupDescription get_Description() { }

	public void InitializeRandomLootObjects(Dictionary<Int32, RandomLootObjectModel> randomLootObjects, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

}

