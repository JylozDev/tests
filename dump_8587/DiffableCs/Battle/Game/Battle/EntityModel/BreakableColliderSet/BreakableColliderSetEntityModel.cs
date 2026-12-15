namespace Game.Battle.EntityModel.BreakableColliderSet;

public class BreakableColliderSetEntityModel : EntityModel
{
	[CompilerGenerated]
	private readonly BreakableColliderSetModel <ServerModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly HashSet<Int32> <VehicleCollisionsIndexes>k__BackingField; //Field offset: 0x20

	public BreakableColliderSetModel ServerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<Int32> VehicleCollisionsIndexes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreakableColliderSetEntityModel(int id, BreakableColliderSetModel serverModel) { }

	[CompilerGenerated]
	public BreakableColliderSetModel get_ServerModel() { }

	[CompilerGenerated]
	public HashSet<Int32> get_VehicleCollisionsIndexes() { }

}

