namespace Models.References.Character.Customizer;

[BinarySerializable]
public class CharacterFHairDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly bool <IsHidden>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <NoHair>k__BackingField; //Field offset: 0x21

	public bool IsHidden
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool NoHair
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterFHairDescription(string id, int index, bool isHidden, bool noHair) { }

	[CompilerGenerated]
	public bool get_IsHidden() { }

	[CompilerGenerated]
	public bool get_NoHair() { }

}

