namespace Models.References.DefenseBlock;

[BinarySerializable]
public class DefenseBlockDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <BaseDefensePoints>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <DefenseModuleSlotsCount>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly int <SpecialModuleSlotsCount>k__BackingField; //Field offset: 0x28

	public int BaseDefensePoints
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int DefenseModuleSlotsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int SpecialModuleSlotsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public DefenseBlockDescription(string id, int index, int baseDefensePoints, int defenseModuleSlotsCount, int specialModuleSlotsCount) { }

	[CompilerGenerated]
	public int get_BaseDefensePoints() { }

	[CompilerGenerated]
	public int get_DefenseModuleSlotsCount() { }

	[CompilerGenerated]
	public int get_SpecialModuleSlotsCount() { }

}

