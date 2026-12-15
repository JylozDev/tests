namespace Models.Data.Settlement.Storage;

public class StorageBoxData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsOpened>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsEmpty>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly BreachEntityData <BreachData>k__BackingField; //Field offset: 0x30

	public BreachEntityData BreachData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsEmpty
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsOpened
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public StorageBoxData(BreachEntityData breachEntityData) { }

	[CompilerGenerated]
	public BreachEntityData get_BreachData() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsEmpty() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsOpened() { }

}

