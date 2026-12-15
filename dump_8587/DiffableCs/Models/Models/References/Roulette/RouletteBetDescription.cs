namespace Models.References.Roulette;

[BinarySerializable]
public class RouletteBetDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly RouletteBetType <Type>k__BackingField; //Field offset: 0x20

	public RouletteBetType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public RouletteBetDescription(string id, int index, RouletteBetType type) { }

	[CompilerGenerated]
	public RouletteBetType get_Type() { }

}

