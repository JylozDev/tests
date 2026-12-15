namespace Models.References.KinematicObject;

[BinarySerializable]
[Nullable(0)]
[NullableContext(1)]
public class KinematicObjectsControllerDescription
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass40_0
	{
		[Nullable(0)]
		public KinematicObjectMovementStateDescription startState; //Field offset: 0x10

		public <>c__DisplayClass40_0() { }

		internal KinematicObjectMovementStateDescription <New>b__0() { }

	}

	public KinematicObjectDescription[] KinematicObjectsArray; //Field offset: 0x10
	public KinematicObjectMovementDescription[] KinematicObjectsMovementArray; //Field offset: 0x18
	public IReadOnlyDictionary<Int32, DamageZoneDescription> KinematicObjectsDamageZones; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <StateChangeDuration>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly long <StateChangeCooldown>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Func<KinematicObjectMovementStateDescription> <StartStateFunc>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly bool <InstantReset>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[Nullable(2)]
	private readonly InteractDescription <CharacterInteractDescription>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[Nullable(2)]
	private readonly InteractDescription <VehicleInteractDescription>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Lazy<HashSet`1<KinematicObjectMovementStateDescription>> <SearchObstaclesTransitionsLazy>k__BackingField; //Field offset: 0x58

	public bool CanUseCharacterDistantStateChange
	{
		 get { } //Length: 9
	}

	public bool CanUseVehicleDistantStateChange
	{
		 get { } //Length: 9
	}

	[Nullable(2)]
	public InteractDescription CharacterInteractDescription
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
	}

	public bool HasStateChangeCooldown
	{
		 get { } //Length: 9
	}

	public bool InstantReset
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public ReadOnlySpan<KinematicObjectDescription> KinematicObjects
	{
		 get { } //Length: 108
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public ReadOnlySpan<KinematicObjectMovementDescription> KinematicObjectsMovement
	{
		 get { } //Length: 108
	}

	public HashSet<KinematicObjectMovementStateDescription> SearchObstaclesTransitions
	{
		 get { } //Length: 68
	}

	public Lazy<HashSet`1<KinematicObjectMovementStateDescription>> SearchObstaclesTransitionsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public KinematicObjectMovementStateDescription StartState
	{
		 get { } //Length: 37
	}

	public Func<KinematicObjectMovementStateDescription> StartStateFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long StateChangeCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long StateChangeDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Nullable(2)]
	public InteractDescription VehicleInteractDescription
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
	}

	public KinematicObjectsControllerDescription(KinematicObjectDescription[] kinematicObjectsArray, KinematicObjectMovementDescription[] kinematicObjectsMovementArray, IReadOnlyDictionary<Int32, DamageZoneDescription> kinematicObjectsDamageZones, long stateChangeDuration, long stateChangeCooldown, Func<KinematicObjectMovementStateDescription> startStateFunc, bool instantReset, InteractDescription characterInteractDescription, InteractDescription vehicleInteractDescription, Lazy<HashSet`1<KinematicObjectMovementStateDescription>> searchObstaclesTransitionsLazy) { }

	public bool get_CanUseCharacterDistantStateChange() { }

	public bool get_CanUseVehicleDistantStateChange() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public InteractDescription get_CharacterInteractDescription() { }

	public bool get_HasStateChangeCooldown() { }

	[CompilerGenerated]
	public bool get_InstantReset() { }

	public ReadOnlySpan<KinematicObjectDescription> get_KinematicObjects() { }

	public ReadOnlySpan<KinematicObjectMovementDescription> get_KinematicObjectsMovement() { }

	public HashSet<KinematicObjectMovementStateDescription> get_SearchObstaclesTransitions() { }

	[CompilerGenerated]
	public Lazy<HashSet`1<KinematicObjectMovementStateDescription>> get_SearchObstaclesTransitionsLazy() { }

	public KinematicObjectMovementStateDescription get_StartState() { }

	[CompilerGenerated]
	public Func<KinematicObjectMovementStateDescription> get_StartStateFunc() { }

	[CompilerGenerated]
	public long get_StateChangeCooldown() { }

	[CompilerGenerated]
	public long get_StateChangeDuration() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public InteractDescription get_VehicleInteractDescription() { }

	public static KinematicObjectsControllerDescription New(KinematicObjectDescription[] kinematicObjectsArray, KinematicObjectMovementDescription[] kinematicObjectsMovementArray, long stateChangeDuration, long stateChangeCooldown, KinematicObjectMovementStateDescription startState, bool instantReset, InteractDescription characterInteractDescription, InteractDescription vehicleInteractDescription, HashSet<KinematicObjectMovementStateDescription> searchObstaclesTransitions) { }

	public static KinematicObjectsControllerDescription New(KinematicObjectDescription[] kinematicObjectsArray, KinematicObjectMovementDescription[] kinematicObjectsMovementArray, IReadOnlyDictionary<Int32, DamageZoneDescription> kinematicObjectsDamageZones, long stateChangeDuration, long stateChangeCooldown, KinematicObjectMovementStateDescription startState, bool instantReset, InteractDescription characterInteractDescription, InteractDescription vehicleInteractDescription, HashSet<KinematicObjectMovementStateDescription> searchObstaclesTransitions) { }

}

