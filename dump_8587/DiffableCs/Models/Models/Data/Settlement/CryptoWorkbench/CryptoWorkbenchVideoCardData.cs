namespace Models.Data.Settlement.CryptoWorkbench;

public class CryptoWorkbenchVideoCardData : CompositeData
{
	[CompilerGenerated]
	private readonly ReferenceData<VideoCardDescription> <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <Durability>k__BackingField; //Field offset: 0x28

	public ReferenceData<VideoCardDescription> Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> Durability
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CryptoWorkbenchVideoCardData() { }

	[CompilerGenerated]
	public ReferenceData<VideoCardDescription> get_Description() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_Durability() { }

}

