namespace Models.Data;

public class ClanConquestObjectsData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ClanConquestObjectTypeDescription, ClanConquestObjectData> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal ClanConquestObjectData <.ctor>b__0_0(ClanConquestObjectTypeDescription _) { }

	}

	[CompilerGenerated]
	private readonly MigrationVersionData <MigrationVersion>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ReferenceMapData<ClanConquestObjectTypeDescription, ClanConquestObjectData> <Objects>k__BackingField; //Field offset: 0x28

	public MigrationVersionData MigrationVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<ClanConquestObjectTypeDescription, ClanConquestObjectData> Objects
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanConquestObjectsData() { }

	[CompilerGenerated]
	public MigrationVersionData get_MigrationVersion() { }

	[CompilerGenerated]
	public ReferenceMapData<ClanConquestObjectTypeDescription, ClanConquestObjectData> get_Objects() { }

}

