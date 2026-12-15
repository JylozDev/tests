namespace Models.Data;

public class LootNodeData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Steps>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<UnlockStateDescription> <UnlockState>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsEmpty>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<Boolean> IsEmpty
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> Steps
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<UnlockStateDescription> UnlockState
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LootNodeData() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsEmpty() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Steps() { }

	[CompilerGenerated]
	public IPrimitiveData<UnlockStateDescription> get_UnlockState() { }

}

