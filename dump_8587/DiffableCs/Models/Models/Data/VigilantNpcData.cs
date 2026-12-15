namespace Models.Data;

public class VigilantNpcData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<VigilantNpcStateDescription> <State>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Progress>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <CallTs>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <CashWithdrawalEventToggle>k__BackingField; //Field offset: 0x38

	public IPrimitiveData<Int64> CallTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> CashWithdrawalEventToggle
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> Progress
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<VigilantNpcStateDescription> State
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VigilantNpcData(LocationVigilantNpcDescription vigilantNpcDescription) { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_CallTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_CashWithdrawalEventToggle() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Progress() { }

	[CompilerGenerated]
	public IPrimitiveData<VigilantNpcStateDescription> get_State() { }

}

