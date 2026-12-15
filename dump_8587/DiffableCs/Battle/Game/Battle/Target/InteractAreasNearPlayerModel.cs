namespace Game.Battle.Target;

public class InteractAreasNearPlayerModel
{
	[CompilerGenerated]
	private readonly RegularGrid <DynamicInteractAreaTargetEntitiesRegularGrid>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly HashSet<InteractAreasTargetObject> <InteractAreasNearToPlayer>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Dictionary<Int32, InteractAreasTargetObject> <TargetByGridId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Dictionary<InteractAreasTargetObject, IDisposableUpdater> <RegularGridUpdaters>k__BackingField; //Field offset: 0x28
	public int GeneratorGridId; //Field offset: 0x30

	public RegularGrid DynamicInteractAreaTargetEntitiesRegularGrid
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<InteractAreasTargetObject> InteractAreasNearToPlayer
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<InteractAreasTargetObject, IDisposableUpdater> RegularGridUpdaters
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Dictionary<Int32, InteractAreasTargetObject> TargetByGridId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InteractAreasNearPlayerModel(LocationDescription locationDescription) { }

	[CompilerGenerated]
	public RegularGrid get_DynamicInteractAreaTargetEntitiesRegularGrid() { }

	[CompilerGenerated]
	public HashSet<InteractAreasTargetObject> get_InteractAreasNearToPlayer() { }

	[CompilerGenerated]
	public Dictionary<InteractAreasTargetObject, IDisposableUpdater> get_RegularGridUpdaters() { }

	[CompilerGenerated]
	public Dictionary<Int32, InteractAreasTargetObject> get_TargetByGridId() { }

}

