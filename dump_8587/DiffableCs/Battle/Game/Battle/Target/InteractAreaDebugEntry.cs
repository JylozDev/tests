namespace Game.Battle.Target;

[IsReadOnly]
public struct InteractAreaDebugEntry
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Areas>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly InteractAreaHitResult <Result>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <AreAreasInLocalSpace>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly IPositionModel <PositionModel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IRotationModel <RotationModel>k__BackingField; //Field offset: 0x58

	public bool AreAreasInLocalSpace
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<OBB> Areas
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 3
	}

	public IPositionModel PositionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InteractAreaHitResult Result
	{
		[CompilerGenerated]
		 get { } //Length: 43
	}

	public IRotationModel RotationModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InteractAreaDebugEntry(int entityId, IReadOnlyList<OBB> areas, InteractAreaHitResult result, bool areAreasInLocalSpace, IPositionModel positionModel, IRotationModel rotationModel) { }

	[CompilerGenerated]
	public bool get_AreAreasInLocalSpace() { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Areas() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public IPositionModel get_PositionModel() { }

	[CompilerGenerated]
	public InteractAreaHitResult get_Result() { }

	[CompilerGenerated]
	public IRotationModel get_RotationModel() { }

}

