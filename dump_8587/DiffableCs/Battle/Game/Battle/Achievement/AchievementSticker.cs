namespace Game.Battle.Achievement;

public class AchievementSticker : IEquatable<AchievementSticker>
{
	[CompilerGenerated]
	private readonly string <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ImprisonmentAwardItemDescription[] <Rewards>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly AchievementStickerView <View>k__BackingField; //Field offset: 0x20

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public string Id
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ImprisonmentAwardItemDescription[] Rewards
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public AchievementStickerView View
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public AchievementSticker(string Id, ImprisonmentAwardItemDescription[] Rewards, AchievementStickerView View) { }

	[CompilerGenerated]
	protected AchievementSticker(AchievementSticker original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override AchievementSticker <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string Id, out ImprisonmentAwardItemDescription[] Rewards, out AchievementStickerView View) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(AchievementSticker other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public string get_Id() { }

	[CompilerGenerated]
	public ImprisonmentAwardItemDescription[] get_Rewards() { }

	[CompilerGenerated]
	public AchievementStickerView get_View() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(AchievementSticker left, AchievementSticker right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(AchievementSticker left, AchievementSticker right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Id(string value) { }

	[CompilerGenerated]
	public void set_Rewards(ImprisonmentAwardItemDescription[] value) { }

	[CompilerGenerated]
	public void set_View(AchievementStickerView value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

