namespace Models.References.Clan;

[BinarySerializable]
public class ClanSearchConfig
{
	[CompilerGenerated]
	private readonly int <MaxResultCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ExpiringResourceDescription <ResourceDescription>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <MinLength>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <MaxLength>k__BackingField; //Field offset: 0x24

	public int MaxLength
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxResultCount
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int MinLength
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ExpiringResourceDescription ResourceDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanSearchConfig(int maxResultCount, ExpiringResourceDescription resourceDescription, int minLength, int maxLength) { }

	[CompilerGenerated]
	public int get_MaxLength() { }

	[CompilerGenerated]
	public int get_MaxResultCount() { }

	[CompilerGenerated]
	public int get_MinLength() { }

	[CompilerGenerated]
	public ExpiringResourceDescription get_ResourceDescription() { }

	public bool Validate(string name) { }

}

