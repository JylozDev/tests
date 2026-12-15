namespace Models.Models.BuilderDoor;

public class BuilderDoorModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DoorBreakableColliderDescription, IPrimitiveData`1<Boolean>> <>9__0_0; //Field offset: 0x8
		public static Func<Int32, BreakableColliderHitData> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal IPrimitiveData<Boolean> <.ctor>b__0_0(DoorBreakableColliderDescription _) { }

		internal BreakableColliderHitData <.ctor>b__0_1(int _) { }

	}

	[CompilerGenerated]
	private readonly BuilderDoorInitializeModel <Initialize>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly BuilderDoorDestroyModel <Destroy>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly DescriptionModel<LocationBuilderDoorDescription> <DescriptionModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DoorModel <DoorModel>k__BackingField; //Field offset: 0x28

	public DescriptionModel<LocationBuilderDoorDescription> DescriptionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuilderDoorDestroyModel Destroy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DoorModel DoorModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuilderDoorInitializeModel Initialize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuilderDoorModel(BuilderDoorData data) { }

	[CompilerGenerated]
	public DescriptionModel<LocationBuilderDoorDescription> get_DescriptionModel() { }

	[CompilerGenerated]
	public BuilderDoorDestroyModel get_Destroy() { }

	[CompilerGenerated]
	public DoorModel get_DoorModel() { }

	[CompilerGenerated]
	public BuilderDoorInitializeModel get_Initialize() { }

}

