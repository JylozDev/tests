namespace Models.Data;

public class PointOfInterestData : CompositeData
{
	[CompilerGenerated]
	private readonly LocationPointOfInterestDescription <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <CooldownEndTs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <DamageSoundToggle>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <ItemSoundToggle>k__BackingField; //Field offset: 0x38

	public IPrimitiveData<Int64> CooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> DamageSoundToggle
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationPointOfInterestDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> ItemSoundToggle
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PointOfInterestData(LocationPointOfInterestDescription description) { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_CooldownEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_DamageSoundToggle() { }

	[CompilerGenerated]
	public LocationPointOfInterestDescription get_Description() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_ItemSoundToggle() { }

}

