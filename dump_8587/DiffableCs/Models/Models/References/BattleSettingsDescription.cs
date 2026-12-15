namespace Models.References;

[BinarySerializable]
public class BattleSettingsDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<LocationCharacterSlotsDescription> <CharacterSlotsFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<PlayerRoleDescription> <StartRoleFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <MaxCopsCount>k__BackingField; //Field offset: 0x30

	public LocationCharacterSlotsDescription CharacterSlots
	{
		 get { } //Length: 37
	}

	public Func<LocationCharacterSlotsDescription> CharacterSlotsFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MaxCopsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public PlayerRoleDescription StartRole
	{
		 get { } //Length: 37
	}

	public Func<PlayerRoleDescription> StartRoleFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleSettingsDescription(string id, int index, Func<LocationCharacterSlotsDescription> characterSlotsFunc, Func<PlayerRoleDescription> startRoleFunc, int maxCopsCount) { }

	public LocationCharacterSlotsDescription get_CharacterSlots() { }

	[CompilerGenerated]
	public Func<LocationCharacterSlotsDescription> get_CharacterSlotsFunc() { }

	[CompilerGenerated]
	public int get_MaxCopsCount() { }

	public PlayerRoleDescription get_StartRole() { }

	[CompilerGenerated]
	public Func<PlayerRoleDescription> get_StartRoleFunc() { }

}

