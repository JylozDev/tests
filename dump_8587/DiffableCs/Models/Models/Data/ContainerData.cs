namespace Models.Data;

public class ContainerData : CompositeData
{
	[CompilerGenerated]
	private readonly LocationContainerDescription <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<UnlockStateDescription> <UnlockState>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsEmpty>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <DrillEndTs>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <CashWithdrawalEventToggle>k__BackingField; //Field offset: 0x40

	public IPrimitiveData<Boolean> CashWithdrawalEventToggle
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationContainerDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> DrillEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsEmpty
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<UnlockStateDescription> UnlockState
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ContainerData(LocationContainerDescription description) { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_CashWithdrawalEventToggle() { }

	[CompilerGenerated]
	public LocationContainerDescription get_Description() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_DrillEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsEmpty() { }

	[CompilerGenerated]
	public IPrimitiveData<UnlockStateDescription> get_UnlockState() { }

}

