namespace Game.Start;

public class PreparedStartGameResult : IEquatable<PreparedStartGameResult>
{
	[CompilerGenerated]
	private readonly GameConfig <GameConfig>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SettingsModel <Settings>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly References <References>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ValueFileStorage <SettingsStorage>k__BackingField; //Field offset: 0x28

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public GameConfig GameConfig
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public References References
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SettingsModel Settings
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ValueFileStorage SettingsStorage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public PreparedStartGameResult(GameConfig GameConfig, SettingsModel Settings, References References, ValueFileStorage SettingsStorage) { }

	[CompilerGenerated]
	protected PreparedStartGameResult(PreparedStartGameResult original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override PreparedStartGameResult <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out GameConfig GameConfig, out SettingsModel Settings, out References References, out ValueFileStorage SettingsStorage) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(PreparedStartGameResult other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public GameConfig get_GameConfig() { }

	[CompilerGenerated]
	public References get_References() { }

	[CompilerGenerated]
	public SettingsModel get_Settings() { }

	[CompilerGenerated]
	public ValueFileStorage get_SettingsStorage() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(PreparedStartGameResult left, PreparedStartGameResult right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(PreparedStartGameResult left, PreparedStartGameResult right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_GameConfig(GameConfig value) { }

	[CompilerGenerated]
	public void set_References(References value) { }

	[CompilerGenerated]
	public void set_Settings(SettingsModel value) { }

	[CompilerGenerated]
	public void set_SettingsStorage(ValueFileStorage value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

