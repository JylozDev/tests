namespace Models.Data.Vehicle;

public class CharacterChangedCarUpgradesData : CompositeData
{
	[CompilerGenerated]
	private readonly CarUpgradesSlotsData <CarUpgradesSlots>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <HasChanges>k__BackingField; //Field offset: 0x28

	public CarUpgradesSlotsData CarUpgradesSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> HasChanges
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterChangedCarUpgradesData() { }

	[CompilerGenerated]
	public CarUpgradesSlotsData get_CarUpgradesSlots() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_HasChanges() { }

}

