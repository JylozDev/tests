namespace Models.Models.MetalDetector;

public class MetalDetectorModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private PhysicsBodyId <DetectAreaBodyId>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly LocationMetalDetectorDescription <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsSignal>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly MetalDetectorInitializeModel <MetalDetectorInitializeModel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly MetalDetectorDestroyModel <MetalDetectorDestroyModel>k__BackingField; //Field offset: 0x38

	public LocationMetalDetectorDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PhysicsBodyId DetectAreaBodyId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public IPrimitiveModel<Boolean> IsSignal
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MetalDetectorDestroyModel MetalDetectorDestroyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MetalDetectorInitializeModel MetalDetectorInitializeModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MetalDetectorModel(int id, MetalDetectorData data) { }

	[CompilerGenerated]
	public LocationMetalDetectorDescription get_Description() { }

	[CompilerGenerated]
	public PhysicsBodyId get_DetectAreaBodyId() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsSignal() { }

	[CompilerGenerated]
	public MetalDetectorDestroyModel get_MetalDetectorDestroyModel() { }

	[CompilerGenerated]
	public MetalDetectorInitializeModel get_MetalDetectorInitializeModel() { }

	[CompilerGenerated]
	public void set_DetectAreaBodyId(PhysicsBodyId value) { }

}

