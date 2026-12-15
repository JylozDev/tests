namespace Models.Data.Settlement.PlotContainer;

public class PlotContainerData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsOpened>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsEmpty>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly BreachEntityData <BreachEntityData>k__BackingField; //Field offset: 0x30

	public BreachEntityData BreachEntityData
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

	public PlotContainerData(BreachEntityData breachEntityData) { }

	[CompilerGenerated]
	public BreachEntityData get_BreachEntityData() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsEmpty() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsOpened() { }

}

