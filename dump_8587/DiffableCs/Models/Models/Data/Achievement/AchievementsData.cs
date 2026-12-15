namespace Models.Data.Achievement;

public class AchievementsData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<AchievementDescription, IPrimitiveData`1<Int32>> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IPrimitiveData<Int32> <.ctor>b__0_0(AchievementDescription _) { }

	}

	[CompilerGenerated]
	private readonly SetData<AchievementDescription> <AchievementsCompleted>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DictionaryData<AchievementDescription, IPrimitiveData`1<Int32>> <AchievementsInProgress>k__BackingField; //Field offset: 0x28

	public SetData<AchievementDescription> AchievementsCompleted
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DictionaryData<AchievementDescription, IPrimitiveData`1<Int32>> AchievementsInProgress
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AchievementsData() { }

	public void Clear() { }

	[CompilerGenerated]
	public SetData<AchievementDescription> get_AchievementsCompleted() { }

	[CompilerGenerated]
	public DictionaryData<AchievementDescription, IPrimitiveData`1<Int32>> get_AchievementsInProgress() { }

}

