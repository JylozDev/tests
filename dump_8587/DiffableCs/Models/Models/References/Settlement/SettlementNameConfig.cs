namespace Models.References.Settlement;

[BinarySerializable]
public class SettlementNameConfig
{
	[CompilerGenerated]
	private readonly int <MinLength>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <MaxLength>k__BackingField; //Field offset: 0x14

	public int MaxLength
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MinLength
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public SettlementNameConfig(int minLength, int maxLength) { }

	[CompilerGenerated]
	public int get_MaxLength() { }

	[CompilerGenerated]
	public int get_MinLength() { }

	public bool Validate(string name) { }

}

