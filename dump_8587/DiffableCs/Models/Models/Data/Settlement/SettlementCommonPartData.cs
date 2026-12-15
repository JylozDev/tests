namespace Models.Data.Settlement;

public class SettlementCommonPartData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <SpotsPresetIndex>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsSectorHasOwner>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsCentralSectorHasOwner>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <HasOwner>k__BackingField; //Field offset: 0x38

	public IPrimitiveData<Boolean> HasOwner
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsCentralSectorHasOwner
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsSectorHasOwner
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> SpotsPresetIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SettlementCommonPartData() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_HasOwner() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsCentralSectorHasOwner() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsSectorHasOwner() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_SpotsPresetIndex() { }

}

