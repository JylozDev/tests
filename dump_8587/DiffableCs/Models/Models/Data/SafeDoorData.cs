namespace Models.Data;

public class SafeDoorData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsUnlocked>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <UnlockEndTs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsWaitingForTransition>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<Boolean> IsUnlocked
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsWaitingForTransition
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> UnlockEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SafeDoorData() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsUnlocked() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsWaitingForTransition() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_UnlockEndTs() { }

}

