namespace Models.Data;

public class PersonalRepositoryData : CompositeData
{
	[CompilerGenerated]
	private readonly InventoryData <Inventory>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <LineCount>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <TakeOnlyLinesCount>k__BackingField; //Field offset: 0x30

	public InventoryData Inventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> LineCount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> TakeOnlyLinesCount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PersonalRepositoryData() { }

	[CompilerGenerated]
	public InventoryData get_Inventory() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_LineCount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_TakeOnlyLinesCount() { }

}

