namespace Models.Models.PointOfInterest;

public class PointOfInterestModel
{
	private readonly IPrimitiveData<Int64> _cooldownEndTsData; //Field offset: 0x10
	private readonly IPrimitiveData<Boolean> _damageSoundToggleData; //Field offset: 0x18
	private readonly IPrimitiveData<Boolean> _itemSoundToggleData; //Field offset: 0x20
	private long _lastItemSoundTickIndex; //Field offset: 0x28
	private long _lastDamageSoundTickIndex; //Field offset: 0x30
	[CompilerGenerated]
	private readonly LocationPointOfInterestDescription <Description>k__BackingField; //Field offset: 0x38

	public long CooldownEndTs
	{
		 get { } //Length: 70
	}

	public bool DamageSoundToggle
	{
		 get { } //Length: 70
	}

	public LocationPointOfInterestDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool ItemSoundToggle
	{
		 get { } //Length: 70
	}

	public PointOfInterestModel(PointOfInterestData data) { }

	public long get_CooldownEndTs() { }

	public bool get_DamageSoundToggle() { }

	[CompilerGenerated]
	public LocationPointOfInterestDescription get_Description() { }

	public bool get_ItemSoundToggle() { }

	public bool IsOnCooldown(long now) { }

	public void SetCooldownEndTs(long cooldownEndTs) { }

	public void ToggleDamageSound(long tickIndex) { }

	public void ToggleItemSound(long tickIndex) { }

}

