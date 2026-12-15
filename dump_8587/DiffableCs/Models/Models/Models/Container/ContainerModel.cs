namespace Models.Models.Container;

public class ContainerModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly LocationContainerDescription <Description>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPositionModel <InteractPositionModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPositionModel <PositionModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveModel<UnlockStateDescription> <UnlockState>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsEmpty>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <DrillEndTs>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly CashWithdrawalEventModel <CashWithdrawalEventToggle>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly NoReplicationPrimitiveModel<Int32> <DrillInitiatorEntityId>k__BackingField; //Field offset: 0x50

	public CashWithdrawalEventModel CashWithdrawalEventToggle
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationContainerDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int64> DrillEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public NoReplicationPrimitiveModel<Int32> DrillInitiatorEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HasDrill
	{
		 get { } //Length: 127
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public IPositionModel InteractPositionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Boolean> IsEmpty
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPositionModel PositionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<UnlockStateDescription> UnlockState
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ContainerModel(int id, ContainerData data) { }

	public void FinishDrill() { }

	[CompilerGenerated]
	public CashWithdrawalEventModel get_CashWithdrawalEventToggle() { }

	[CompilerGenerated]
	public LocationContainerDescription get_Description() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_DrillEndTs() { }

	[CompilerGenerated]
	public NoReplicationPrimitiveModel<Int32> get_DrillInitiatorEntityId() { }

	public bool get_HasDrill() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public IPositionModel get_InteractPositionModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsEmpty() { }

	[CompilerGenerated]
	public IPositionModel get_PositionModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<UnlockStateDescription> get_UnlockState() { }

	public bool IsBeingDrilled(long now) { }

	public void RemoveDrill() { }

	public void StartDrill(long endTs, int initiatorEntityId) { }

}

