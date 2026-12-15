namespace Models.Models.RentSign;

public class RentSignModel
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly RentSignInitializeModel <InitializeModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly RentSignDestroyModel <DestroyModel>k__BackingField; //Field offset: 0x20

	public RentSignDestroyModel DestroyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public RentSignInitializeModel InitializeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RentSignModel(int entityId, OrientedPoint spotPoint) { }

	[CompilerGenerated]
	public RentSignDestroyModel get_DestroyModel() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public RentSignInitializeModel get_InitializeModel() { }

}

