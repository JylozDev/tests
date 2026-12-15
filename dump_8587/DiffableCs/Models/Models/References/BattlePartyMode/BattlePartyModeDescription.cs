namespace Models.References.BattlePartyMode;

[BinarySerializable]
public class BattlePartyModeDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly bool <HasPartySizeBonus>k__BackingField; //Field offset: 0x20

	public bool HasPartySizeBonus
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattlePartyModeDescription(string id, int index, bool hasPartySizeBonus) { }

	[CompilerGenerated]
	public bool get_HasPartySizeBonus() { }

}

