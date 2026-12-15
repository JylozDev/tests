namespace Models.Data.Settlement.Builder;

public class DatabaseCompoundWallData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CompoundWallDoorSlotDescription, DatabaseDoorData> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal DatabaseDoorData <.ctor>b__0_0(CompoundWallDoorSlotDescription _) { }

	}

	[CompilerGenerated]
	private readonly ReferenceMapData<CompoundWallDoorSlotDescription, DatabaseDoorData> <Doors>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DefenseBlockDatabaseData <DefenseBlock>k__BackingField; //Field offset: 0x28

	public DefenseBlockDatabaseData DefenseBlock
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<CompoundWallDoorSlotDescription, DatabaseDoorData> Doors
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DatabaseCompoundWallData() { }

	[CompilerGenerated]
	public DefenseBlockDatabaseData get_DefenseBlock() { }

	[CompilerGenerated]
	public ReferenceMapData<CompoundWallDoorSlotDescription, DatabaseDoorData> get_Doors() { }

}

