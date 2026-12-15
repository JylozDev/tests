namespace Models.References.Achievement;

[BinarySerializable]
public class AchievementDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly int <AmountRequired>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <DiscardedOnRealmLeave>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly bool <IsSharedWithPartyMembers>k__BackingField; //Field offset: 0x25
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<CarDescription>> <LazyCarRewards>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<HelicopterDescription>> <LazyHelicopterRewards>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<WeaponSkinDescription>> <LazyWeaponSkinRewards>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<EmotionDescription>> <LazyEmotionRewards>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<CharacterBodyDescription>> <LazyBodyRewards>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<CharacterFBodyDescription>> <LazyFBodyRewards>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<CharacterBagDescription>> <LazyBagRewards>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<CharacterMaskDescription>> <LazyMaskRewards>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<CharacterKeychainDescription>> <LazyKeychainRewards>k__BackingField; //Field offset: 0x68

	public int AmountRequired
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public IReadOnlyList<CharacterBagDescription> BagRewards
	{
		 get { } //Length: 68
	}

	public IReadOnlyList<CharacterBodyDescription> BodyRewards
	{
		 get { } //Length: 68
	}

	public IReadOnlyList<CarDescription> CarRewards
	{
		 get { } //Length: 68
	}

	public bool DiscardedOnRealmLeave
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<EmotionDescription> EmotionRewards
	{
		 get { } //Length: 68
	}

	public IReadOnlyList<CharacterFBodyDescription> FBodyRewards
	{
		 get { } //Length: 68
	}

	public IReadOnlyList<HelicopterDescription> HelicopterRewards
	{
		 get { } //Length: 68
	}

	public bool IsSharedWithPartyMembers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<CharacterKeychainDescription> KeychainRewards
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<CharacterBagDescription>> LazyBagRewards
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Lazy<IReadOnlyList`1<CharacterBodyDescription>> LazyBodyRewards
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Lazy<IReadOnlyList`1<CarDescription>> LazyCarRewards
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Lazy<IReadOnlyList`1<EmotionDescription>> LazyEmotionRewards
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Lazy<IReadOnlyList`1<CharacterFBodyDescription>> LazyFBodyRewards
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Lazy<IReadOnlyList`1<HelicopterDescription>> LazyHelicopterRewards
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Lazy<IReadOnlyList`1<CharacterKeychainDescription>> LazyKeychainRewards
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Lazy<IReadOnlyList`1<CharacterMaskDescription>> LazyMaskRewards
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Lazy<IReadOnlyList`1<WeaponSkinDescription>> LazyWeaponSkinRewards
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<CharacterMaskDescription> MaskRewards
	{
		 get { } //Length: 68
	}

	public IReadOnlyList<WeaponSkinDescription> WeaponSkinRewards
	{
		 get { } //Length: 68
	}

	public AchievementDescription(string id, int index, int amountRequired, bool discardedOnRealmLeave, bool isSharedWithPartyMembers, Lazy<IReadOnlyList`1<CarDescription>> lazyCarRewards, Lazy<IReadOnlyList`1<HelicopterDescription>> lazyHelicopterRewards, Lazy<IReadOnlyList`1<WeaponSkinDescription>> lazyWeaponSkinRewards, Lazy<IReadOnlyList`1<EmotionDescription>> lazyEmotionRewards, Lazy<IReadOnlyList`1<CharacterBodyDescription>> lazyBodyRewards, Lazy<IReadOnlyList`1<CharacterFBodyDescription>> lazyFBodyRewards, Lazy<IReadOnlyList`1<CharacterBagDescription>> lazyBagRewards, Lazy<IReadOnlyList`1<CharacterMaskDescription>> lazyMaskRewards, Lazy<IReadOnlyList`1<CharacterKeychainDescription>> lazyKeychainRewards) { }

	[CompilerGenerated]
	public int get_AmountRequired() { }

	public IReadOnlyList<CharacterBagDescription> get_BagRewards() { }

	public IReadOnlyList<CharacterBodyDescription> get_BodyRewards() { }

	public IReadOnlyList<CarDescription> get_CarRewards() { }

	[CompilerGenerated]
	public bool get_DiscardedOnRealmLeave() { }

	public IReadOnlyList<EmotionDescription> get_EmotionRewards() { }

	public IReadOnlyList<CharacterFBodyDescription> get_FBodyRewards() { }

	public IReadOnlyList<HelicopterDescription> get_HelicopterRewards() { }

	[CompilerGenerated]
	public bool get_IsSharedWithPartyMembers() { }

	public IReadOnlyList<CharacterKeychainDescription> get_KeychainRewards() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<CharacterBagDescription>> get_LazyBagRewards() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<CharacterBodyDescription>> get_LazyBodyRewards() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<CarDescription>> get_LazyCarRewards() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<EmotionDescription>> get_LazyEmotionRewards() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<CharacterFBodyDescription>> get_LazyFBodyRewards() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<HelicopterDescription>> get_LazyHelicopterRewards() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<CharacterKeychainDescription>> get_LazyKeychainRewards() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<CharacterMaskDescription>> get_LazyMaskRewards() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<WeaponSkinDescription>> get_LazyWeaponSkinRewards() { }

	public IReadOnlyList<CharacterMaskDescription> get_MaskRewards() { }

	public IReadOnlyList<WeaponSkinDescription> get_WeaponSkinRewards() { }

}

