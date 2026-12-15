namespace Epic.OnlineServices.Mods;

public struct UninstallModOptions
{
	[CompilerGenerated]
	private EpicAccountId <LocalUserId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Nullable<ModIdentifier> <Mod>k__BackingField; //Field offset: 0x8

	public EpicAccountId LocalUserId
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Nullable<ModIdentifier> Mod
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 27
		[CompilerGenerated]
		 set { } //Length: 34
	}

	[CompilerGenerated]
	[IsReadOnly]
	public EpicAccountId get_LocalUserId() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Nullable<ModIdentifier> get_Mod() { }

	[CompilerGenerated]
	public void set_LocalUserId(EpicAccountId value) { }

	[CompilerGenerated]
	public void set_Mod(Nullable<ModIdentifier> value) { }

}

