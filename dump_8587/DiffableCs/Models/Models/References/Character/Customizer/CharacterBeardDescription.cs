namespace Models.References.Character.Customizer;

[BinarySerializable]
public class CharacterBeardDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<CharacterSexDescription> <SexDescriptionFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <IsHidden>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <NoBeard>k__BackingField; //Field offset: 0x29

	public bool IsHidden
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool NoBeard
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterSexDescription SexDescription
	{
		 get { } //Length: 37
	}

	public Func<CharacterSexDescription> SexDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterBeardDescription(string id, int index, Func<CharacterSexDescription> sexDescriptionFunc, bool isHidden, bool noBeard) { }

	[CompilerGenerated]
	public bool get_IsHidden() { }

	[CompilerGenerated]
	public bool get_NoBeard() { }

	public CharacterSexDescription get_SexDescription() { }

	[CompilerGenerated]
	public Func<CharacterSexDescription> get_SexDescriptionFunc() { }

}

