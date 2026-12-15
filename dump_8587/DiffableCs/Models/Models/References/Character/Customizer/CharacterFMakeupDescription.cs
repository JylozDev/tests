namespace Models.References.Character.Customizer;

[BinarySerializable]
public class CharacterFMakeupDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly bool <IsHidden>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <IsClear>k__BackingField; //Field offset: 0x21

	public bool IsClear
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsHidden
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterFMakeupDescription(string id, int index, bool isHidden, bool isClear) { }

	[CompilerGenerated]
	public bool get_IsClear() { }

	[CompilerGenerated]
	public bool get_IsHidden() { }

}

