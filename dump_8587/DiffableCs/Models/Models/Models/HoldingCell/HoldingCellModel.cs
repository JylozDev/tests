namespace Models.Models.HoldingCell;

public class HoldingCellModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly HoldingCellDescription <Description>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly HoldingCellInitializeModel <Initialize>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly HoldingCellDestroyModel <Destroy>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly HoldingCellSpawnPointModel <SpawnPointInside>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly HoldingCellSpawnPointModel <SpawnPointOutside>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <LastReleaseTs>k__BackingField; //Field offset: 0x40

	public HoldingCellDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HoldingCellDestroyModel Destroy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public HoldingCellInitializeModel Initialize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int64> LastReleaseTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HoldingCellSpawnPointModel SpawnPointInside
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HoldingCellSpawnPointModel SpawnPointOutside
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HoldingCellModel(int id, HoldingCellData data) { }

	[CompilerGenerated]
	public HoldingCellDescription get_Description() { }

	[CompilerGenerated]
	public HoldingCellDestroyModel get_Destroy() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public HoldingCellInitializeModel get_Initialize() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_LastReleaseTs() { }

	[CompilerGenerated]
	public HoldingCellSpawnPointModel get_SpawnPointInside() { }

	[CompilerGenerated]
	public HoldingCellSpawnPointModel get_SpawnPointOutside() { }

}

