namespace Game.Battle.Target;

public class InteractAreasTargetObject : ITargetObject
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private TargetName <TargetName>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TargetHintObject <TargetHintObject>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IReadOnlyList<OBB> <Areas>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <AreasAreLocalSpace>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Options <Options>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPositionModel <PositionModel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IRotationModel <RotationModel>k__BackingField; //Field offset: 0x58

	public IReadOnlyList<OBB> Areas
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool AreasAreLocalSpace
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public Options Options
	{
		[CompilerGenerated]
		 get { } //Length: 21
	}

	public IPositionModel PositionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IRotationModel RotationModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override TargetHintObject TargetHintObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override TargetName TargetName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public InteractAreasTargetObject(int entityId, IReadOnlyList<OBB> areas, TargetName targetName, Options options, IPositionModel positionModel, TargetHintObject targetHintObject) { }

	public InteractAreasTargetObject(int entityId, IReadOnlyList<OBB> areas, TargetName targetName, Options options, IPositionModel positionModel, IRotationModel rotationModel, TargetHintObject targetHintObject) { }

	[CompilerGenerated]
	public IReadOnlyList<OBB> get_Areas() { }

	[CompilerGenerated]
	public bool get_AreasAreLocalSpace() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public Options get_Options() { }

	[CompilerGenerated]
	public IPositionModel get_PositionModel() { }

	[CompilerGenerated]
	public IRotationModel get_RotationModel() { }

	[CompilerGenerated]
	public override TargetHintObject get_TargetHintObject() { }

	[CompilerGenerated]
	public override TargetName get_TargetName() { }

	[CompilerGenerated]
	public override void set_TargetName(TargetName value) { }

}

