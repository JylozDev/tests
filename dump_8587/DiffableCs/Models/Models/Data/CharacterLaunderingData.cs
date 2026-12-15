namespace Models.Data;

public class CharacterLaunderingData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <DirtyAmount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <CleanAmount>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <LastTickTs>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<Int32> CleanAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> DirtyAmount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> LastTickTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterLaunderingData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_CleanAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_DirtyAmount() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_LastTickTs() { }

}

