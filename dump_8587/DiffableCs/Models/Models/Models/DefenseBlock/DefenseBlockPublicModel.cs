namespace Models.Models.DefenseBlock;

public class DefenseBlockPublicModel
{
	[CompilerGenerated]
	private readonly DescriptionModel<LocationDefenseBlockDescription> <DescriptionModel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <RaidLockTs>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsRaided>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DefenseBlockPublicInitializeModel <InitializeModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly DefenseBlockPublicDestroyModel <DestroyModel>k__BackingField; //Field offset: 0x30

	public DescriptionModel<LocationDefenseBlockDescription> DescriptionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DefenseBlockPublicDestroyModel DestroyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DefenseBlockPublicInitializeModel InitializeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsPartiallyRaided
	{
		 get { } //Length: 127
	}

	public IPrimitiveModel<Boolean> IsRaided
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int64> RaidLockTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DefenseBlockPublicModel(TimestampData raidLockTs, BoolData isRaided) { }

	[CompilerGenerated]
	public DescriptionModel<LocationDefenseBlockDescription> get_DescriptionModel() { }

	[CompilerGenerated]
	public DefenseBlockPublicDestroyModel get_DestroyModel() { }

	[CompilerGenerated]
	public DefenseBlockPublicInitializeModel get_InitializeModel() { }

	public bool get_IsPartiallyRaided() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsRaided() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_RaidLockTs() { }

	public void Repair() { }

}

