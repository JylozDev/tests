namespace Models.References.Container;

[BinarySerializable]
public class LootTriggerDescription : Identified
{
	[CompilerGenerated]
	private readonly bool <CheckSolo>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Func<RobberAuthorityLevelDescription> <AuthorityLevelFunc>k__BackingField; //Field offset: 0x20

	public RobberAuthorityLevelDescription AuthorityLevel
	{
		 get { } //Length: 37
	}

	public Func<RobberAuthorityLevelDescription> AuthorityLevelFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool CheckSolo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LootTriggerDescription(string id, bool checkSolo, Func<RobberAuthorityLevelDescription> authorityLevelFunc) { }

	public RobberAuthorityLevelDescription get_AuthorityLevel() { }

	[CompilerGenerated]
	public Func<RobberAuthorityLevelDescription> get_AuthorityLevelFunc() { }

	[CompilerGenerated]
	public bool get_CheckSolo() { }

}

