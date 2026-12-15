namespace Models.Models.PlotContainer;

public class PlotContainerModel
{
	[CompilerGenerated]
	private readonly LocationPlotContainerDescription <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly InteractableObjectOpenedModel <PlotContainerOpenedModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly PlotContainerInitializeModel <InitializeModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly PlotContainerDestroyModel <DestroyModel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPositionModel <InteractPositionModel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsEmpty>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly BreachStateEntityModel <BreachStateEntityModel>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly HashSet<PhysicsBodyId> <InteractIgnoreRigidBodies>k__BackingField; //Field offset: 0x50

	public BreachStateEntityModel BreachStateEntityModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationPlotContainerDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotContainerDestroyModel DestroyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotContainerInitializeModel InitializeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<PhysicsBodyId> InteractIgnoreRigidBodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPositionModel InteractPositionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Boolean> IsEmpty
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InteractableObjectOpenedModel PlotContainerOpenedModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotContainerModel(LocationPlotContainerDescription description, PlotContainerData data) { }

	[CompilerGenerated]
	public BreachStateEntityModel get_BreachStateEntityModel() { }

	[CompilerGenerated]
	public LocationPlotContainerDescription get_Description() { }

	[CompilerGenerated]
	public PlotContainerDestroyModel get_DestroyModel() { }

	[CompilerGenerated]
	public PlotContainerInitializeModel get_InitializeModel() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	[CompilerGenerated]
	public HashSet<PhysicsBodyId> get_InteractIgnoreRigidBodies() { }

	[CompilerGenerated]
	public IPositionModel get_InteractPositionModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsEmpty() { }

	[CompilerGenerated]
	public InteractableObjectOpenedModel get_PlotContainerOpenedModel() { }

}

