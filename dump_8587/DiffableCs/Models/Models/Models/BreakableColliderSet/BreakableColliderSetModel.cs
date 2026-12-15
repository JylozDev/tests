namespace Models.Models.BreakableColliderSet;

public class BreakableColliderSetModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Width", "Height", "Length"})]
		public static Func<LocationBreakableColliderDescription, ValueTuple`3<Single, Single, Single>> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal ValueTuple<Single, Single, Single> <.ctor>b__0_0(LocationBreakableColliderDescription description) { }

	}

	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly BreakableColliderSetDescription <Description>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly BreakableColliderSetInitializeModel <Initialize>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly BreakableColliderSetDestroyModel <Destroy>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly BreakableColliderSetBodiesModel <Bodies>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ShotEventsModel <ShotEvents>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly BreakableColliderBreakEventsModel <BreakEvents>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IReadOnlyList<BreakableColliderModel> <BreakableColliderModels>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly BreakableColliderHitsModel<LocationBreakableColliderDescription> <Hits>k__BackingField; //Field offset: 0x50

	public BreakableColliderSetBodiesModel Bodies
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<BreakableColliderModel> BreakableColliderModels
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreakableColliderBreakEventsModel BreakEvents
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreakableColliderSetDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreakableColliderSetDestroyModel Destroy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreakableColliderHitsModel<LocationBreakableColliderDescription> Hits
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public BreakableColliderSetInitializeModel Initialize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ShotEventsModel ShotEvents
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreakableColliderSetModel(int id, BreakableColliderSetData data) { }

	[CompilerGenerated]
	public BreakableColliderSetBodiesModel get_Bodies() { }

	[CompilerGenerated]
	public IReadOnlyList<BreakableColliderModel> get_BreakableColliderModels() { }

	[CompilerGenerated]
	public BreakableColliderBreakEventsModel get_BreakEvents() { }

	[CompilerGenerated]
	public BreakableColliderSetDescription get_Description() { }

	[CompilerGenerated]
	public BreakableColliderSetDestroyModel get_Destroy() { }

	[CompilerGenerated]
	public BreakableColliderHitsModel<LocationBreakableColliderDescription> get_Hits() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public BreakableColliderSetInitializeModel get_Initialize() { }

	[CompilerGenerated]
	public ShotEventsModel get_ShotEvents() { }

}

