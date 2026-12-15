namespace Models.Data;

public class LocationDoorData : CompositeData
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
	private readonly IPrimitiveData<DoorStateDescription> <State>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<UnlockStateDescription> <UnlockState>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <LastStateChangeTs>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ReferenceMapData<DoorBreakableColliderDescription, IPrimitiveData`1<Boolean>> <BreakableCollidersBroken>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly DictionaryData<Int32, BreakableColliderHitData> <BreakableCollidersHits>k__BackingField; //Field offset: 0x40

	public ReferenceMapData<DoorBreakableColliderDescription, IPrimitiveData`1<Boolean>> BreakableCollidersBroken
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DictionaryData<Int32, BreakableColliderHitData> BreakableCollidersHits
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> LastStateChangeTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<DoorStateDescription> State
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<UnlockStateDescription> UnlockState
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationDoorData(DoorDescription description) { }

	[CompilerGenerated]
	public ReferenceMapData<DoorBreakableColliderDescription, IPrimitiveData`1<Boolean>> get_BreakableCollidersBroken() { }

	[CompilerGenerated]
	public DictionaryData<Int32, BreakableColliderHitData> get_BreakableCollidersHits() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_LastStateChangeTs() { }

	[CompilerGenerated]
	public IPrimitiveData<DoorStateDescription> get_State() { }

	[CompilerGenerated]
	public IPrimitiveData<UnlockStateDescription> get_UnlockState() { }

}

