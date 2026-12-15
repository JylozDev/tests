namespace Models.Models.LootNode;

public class LootNodeModel
{
	[CompilerGenerated]
	private readonly LocationLootNodeDescription <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly LootNodeStepsModel <StepsModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPrimitiveModel<UnlockStateDescription> <UnlockState>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly LootNodeResetModel <ResetModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsEmptyModel>k__BackingField; //Field offset: 0x30

	public LocationLootNodeDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Boolean> IsEmptyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LootNodeResetModel ResetModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LootNodeStepsModel StepsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<UnlockStateDescription> UnlockState
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LootNodeModel(LootNodeData data, LocationLootNodeDescription description) { }

	[CompilerGenerated]
	public LocationLootNodeDescription get_Description() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsEmptyModel() { }

	[CompilerGenerated]
	public LootNodeResetModel get_ResetModel() { }

	[CompilerGenerated]
	public LootNodeStepsModel get_StepsModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<UnlockStateDescription> get_UnlockState() { }

}

