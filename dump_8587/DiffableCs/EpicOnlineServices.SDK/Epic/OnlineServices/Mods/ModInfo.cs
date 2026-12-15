namespace Epic.OnlineServices.Mods;

public struct ModInfo
{
	[CompilerGenerated]
	private ModIdentifier[] <Mods>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private ModEnumerationType <Type>k__BackingField; //Field offset: 0x8

	public ModIdentifier[] Mods
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ModEnumerationType Type
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public ModIdentifier[] get_Mods() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ModEnumerationType get_Type() { }

	[CompilerGenerated]
	public void set_Mods(ModIdentifier[] value) { }

	[CompilerGenerated]
	public void set_Type(ModEnumerationType value) { }

}

