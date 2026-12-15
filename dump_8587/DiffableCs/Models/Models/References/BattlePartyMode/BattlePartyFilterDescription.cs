namespace Models.References.BattlePartyMode;

[BinarySerializable]
public class BattlePartyFilterDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly IReadOnlyList<Func`1<BattlePartyModeDescription>> <Options>k__BackingField; //Field offset: 0x20

	public IReadOnlyList<Func`1<BattlePartyModeDescription>> Options
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattlePartyFilterDescription(string id, int index, IReadOnlyList<Func`1<BattlePartyModeDescription>> options) { }

	[CompilerGenerated]
	public IReadOnlyList<Func`1<BattlePartyModeDescription>> get_Options() { }

	public bool Match(BattlePartyModeDescription partyMode) { }

}

