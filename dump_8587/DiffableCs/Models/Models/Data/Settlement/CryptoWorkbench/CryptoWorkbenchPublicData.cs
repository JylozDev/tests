namespace Models.Data.Settlement.CryptoWorkbench;

public class CryptoWorkbenchPublicData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<CryptoWorkbenchDescription> <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsActive>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsSlotsEmpty>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<CryptoWorkbenchDescription> Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsSlotsEmpty
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CryptoWorkbenchPublicData() { }

	public CryptoWorkbenchPublicData(CryptoWorkbenchDatabaseData cryptoWorkbenchDatabaseData) { }

	[CompilerGenerated]
	public IPrimitiveData<CryptoWorkbenchDescription> get_Description() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsActive() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsSlotsEmpty() { }

}

