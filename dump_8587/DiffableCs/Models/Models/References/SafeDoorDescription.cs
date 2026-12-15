namespace Models.References;

[BinarySerializable]
public class SafeDoorDescription
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass24_0
	{
		public KinematicObjectsControllerEntityDescription kinematicObjectsController; //Field offset: 0x10

		public <>c__DisplayClass24_0() { }

		internal KinematicObjectsControllerEntityDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly long <UnlockTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<KinematicObjectsControllerEntityDescription> <KinematicObjectsControllerFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly long <OpenDelayTime>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly long <CloseDelayTime>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly InteractDescription <InteractDescription>k__BackingField; //Field offset: 0x40

	public long CloseDelayTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public InteractDescription InteractDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public KinematicObjectsControllerEntityDescription KinematicObjectsController
	{
		 get { } //Length: 37
	}

	public Func<KinematicObjectsControllerEntityDescription> KinematicObjectsControllerFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long OpenDelayTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public long UnlockTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SafeDoorDescription(int entityId, Vector3 position, long unlockTime, Func<KinematicObjectsControllerEntityDescription> kinematicObjectsControllerFunc, long openDelayTime, long closeDelayTime, InteractDescription interactDescription) { }

	[CompilerGenerated]
	public long get_CloseDelayTime() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public InteractDescription get_InteractDescription() { }

	public KinematicObjectsControllerEntityDescription get_KinematicObjectsController() { }

	[CompilerGenerated]
	public Func<KinematicObjectsControllerEntityDescription> get_KinematicObjectsControllerFunc() { }

	[CompilerGenerated]
	public long get_OpenDelayTime() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public long get_UnlockTime() { }

	public static SafeDoorDescription New(int entityId, Vector3 position, long unlockTime, KinematicObjectsControllerEntityDescription kinematicObjectsController, long openDelayTime, long closeDelayTime, InteractDescription interactDescription) { }

}

