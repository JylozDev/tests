namespace Models.References;

[BinarySerializable]
public class SuicideConfig
{
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<UserTargetBattleDescription>> <LazyTargetBattles>k__BackingField; //Field offset: 0x10

	public Lazy<IReadOnlyList`1<UserTargetBattleDescription>> LazyTargetBattles
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<UserTargetBattleDescription> TargetBattles
	{
		 get { } //Length: 68
	}

	public SuicideConfig(Lazy<IReadOnlyList`1<UserTargetBattleDescription>> lazyTargetBattles) { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<UserTargetBattleDescription>> get_LazyTargetBattles() { }

	public IReadOnlyList<UserTargetBattleDescription> get_TargetBattles() { }

}

