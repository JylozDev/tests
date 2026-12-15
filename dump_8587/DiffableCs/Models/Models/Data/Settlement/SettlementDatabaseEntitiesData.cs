namespace Models.Data.Settlement;

public class SettlementDatabaseEntitiesData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<String, DatabaseKinematicObjectsControllerData> <>9__0_0; //Field offset: 0x8
		public static Func<String, DefenseBlockDatabaseData> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal DatabaseKinematicObjectsControllerData <.ctor>b__0_0(string _) { }

		internal DefenseBlockDatabaseData <.ctor>b__0_1(string _) { }

	}

	[CompilerGenerated]
	private readonly DictionaryData<String, DatabaseKinematicObjectsControllerData> <KinematicObjectsControllers>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DictionaryData<String, DefenseBlockDatabaseData> <DefenseBlocks>k__BackingField; //Field offset: 0x28

	public DictionaryData<String, DefenseBlockDatabaseData> DefenseBlocks
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DictionaryData<String, DatabaseKinematicObjectsControllerData> KinematicObjectsControllers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SettlementDatabaseEntitiesData() { }

	[CompilerGenerated]
	public DictionaryData<String, DefenseBlockDatabaseData> get_DefenseBlocks() { }

	[CompilerGenerated]
	public DictionaryData<String, DatabaseKinematicObjectsControllerData> get_KinematicObjectsControllers() { }

}

