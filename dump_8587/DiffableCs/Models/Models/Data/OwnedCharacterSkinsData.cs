namespace Models.Data;

public class OwnedCharacterSkinsData : CompositeData
{
	[CompilerGenerated]
	private readonly SetData<CharacterBodyDescription> <Bodies>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly SetData<CharacterFBodyDescription> <FBodies>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly SetData<CharacterBagDescription> <Bags>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly SetData<CharacterMaskDescription> <Masks>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly SetData<CharacterKeychainDescription> <Keychains>k__BackingField; //Field offset: 0x40

	public SetData<CharacterBagDescription> Bags
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SetData<CharacterBodyDescription> Bodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SetData<CharacterFBodyDescription> FBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SetData<CharacterKeychainDescription> Keychains
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SetData<CharacterMaskDescription> Masks
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public OwnedCharacterSkinsData() { }

	private static SetData<T> Build(int capacity, ReadOnlyEnum<T> enum) { }

	[CompilerGenerated]
	public SetData<CharacterBagDescription> get_Bags() { }

	[CompilerGenerated]
	public SetData<CharacterBodyDescription> get_Bodies() { }

	[CompilerGenerated]
	public SetData<CharacterFBodyDescription> get_FBodies() { }

	[CompilerGenerated]
	public SetData<CharacterKeychainDescription> get_Keychains() { }

	[CompilerGenerated]
	public SetData<CharacterMaskDescription> get_Masks() { }

}

