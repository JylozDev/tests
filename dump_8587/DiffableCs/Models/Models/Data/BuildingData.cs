namespace Models.Data;

public class BuildingData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<RandomLootObjectDescription, RandomLootObjectData> <>9__0_0; //Field offset: 0x8
		public static Func<StaticLootObjectDescription, IPrimitiveData`1<Boolean>> <>9__0_1; //Field offset: 0x10
		public static Func<LocationCameraDescription, CameraData> <>9__0_2; //Field offset: 0x18
		public static Func<LocationNpcDescription, VigilantNpcData> <>9__0_3; //Field offset: 0x20
		public static Func<LocationLootNodeDescription, LootNodeData> <>9__0_4; //Field offset: 0x28
		public static Func<LocationCumulativeChargerDescription, CumulativeChargerData> <>9__0_5; //Field offset: 0x30
		public static Func<LocationCopEquipBoxDescription, IPrimitiveData`1<Boolean>> <>9__0_6; //Field offset: 0x38
		public static Func<LocationStaticCargoDescription, IPrimitiveData`1<Boolean>> <>9__0_7; //Field offset: 0x40
		public static Func<LocationRandomCargoDescription, RandomCargoData> <>9__0_8; //Field offset: 0x48
		public static Func<LocationAccessEntityDescription, AccessEntityData> <>9__0_9; //Field offset: 0x50

		private static <>c() { }

		public <>c() { }

		internal RandomLootObjectData <.ctor>b__0_0(RandomLootObjectDescription _) { }

		internal IPrimitiveData<Boolean> <.ctor>b__0_1(StaticLootObjectDescription _) { }

		internal CameraData <.ctor>b__0_2(LocationCameraDescription _) { }

		internal VigilantNpcData <.ctor>b__0_3(LocationNpcDescription npcDescription) { }

		internal LootNodeData <.ctor>b__0_4(LocationLootNodeDescription _) { }

		internal CumulativeChargerData <.ctor>b__0_5(LocationCumulativeChargerDescription _) { }

		internal IPrimitiveData<Boolean> <.ctor>b__0_6(LocationCopEquipBoxDescription _) { }

		internal IPrimitiveData<Boolean> <.ctor>b__0_7(LocationStaticCargoDescription _) { }

		internal RandomCargoData <.ctor>b__0_8(LocationRandomCargoDescription _) { }

		internal AccessEntityData <.ctor>b__0_9(LocationAccessEntityDescription accessEntityDescription) { }

	}

	[CompilerGenerated]
	private readonly LocationBuildingDescription <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ResetTs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ResetEmptyAttempts>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ReferenceMapData<LocationCopEquipBoxDescription, IPrimitiveData`1<Boolean>> <CopEquipBoxes>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ReferenceMapData<RandomLootObjectDescription, RandomLootObjectData> <RandomLootObjects>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ReferenceMapData<StaticLootObjectDescription, IPrimitiveData`1<Boolean>> <StaticLootObjects>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly ReferenceMapData<LocationCameraDescription, CameraData> <Cameras>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly ReferenceMapData<LocationNpcDescription, VigilantNpcData> <VigilantNpcs>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ReferenceMapData<LocationLootNodeDescription, LootNodeData> <LootNodes>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly ReferenceMapData<LocationCumulativeChargerDescription, CumulativeChargerData> <CumulativeChargers>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly ReferenceMapData<LocationStaticCargoDescription, IPrimitiveData`1<Boolean>> <StaticCargos>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly ReferenceMapData<LocationRandomCargoDescription, RandomCargoData> <RandomCargos>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly ReferenceMapData<LocationAccessEntityDescription, AccessEntityData> <AccessEntities>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly SafeDoorData <SafeDoor>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly SafeClosePanelData <SafeClosePanel>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <AlarmTs>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsAlarm>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsHackedSecurityPanel>k__BackingField; //Field offset: 0xA8

	public ReferenceMapData<LocationAccessEntityDescription, AccessEntityData> AccessEntities
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> AlarmTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReferenceMapData<LocationCameraDescription, CameraData> Cameras
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<LocationCopEquipBoxDescription, IPrimitiveData`1<Boolean>> CopEquipBoxes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<LocationCumulativeChargerDescription, CumulativeChargerData> CumulativeChargers
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationBuildingDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsAlarm
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsHackedSecurityPanel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReferenceMapData<LocationLootNodeDescription, LootNodeData> LootNodes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<LocationRandomCargoDescription, RandomCargoData> RandomCargos
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<RandomLootObjectDescription, RandomLootObjectData> RandomLootObjects
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> ResetEmptyAttempts
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> ResetTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SafeClosePanelData SafeClosePanel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SafeDoorData SafeDoor
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReferenceMapData<LocationStaticCargoDescription, IPrimitiveData`1<Boolean>> StaticCargos
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<StaticLootObjectDescription, IPrimitiveData`1<Boolean>> StaticLootObjects
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<LocationNpcDescription, VigilantNpcData> VigilantNpcs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuildingData(LocationBuildingDescription description) { }

	[CompilerGenerated]
	public ReferenceMapData<LocationAccessEntityDescription, AccessEntityData> get_AccessEntities() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_AlarmTs() { }

	[CompilerGenerated]
	public ReferenceMapData<LocationCameraDescription, CameraData> get_Cameras() { }

	[CompilerGenerated]
	public ReferenceMapData<LocationCopEquipBoxDescription, IPrimitiveData`1<Boolean>> get_CopEquipBoxes() { }

	[CompilerGenerated]
	public ReferenceMapData<LocationCumulativeChargerDescription, CumulativeChargerData> get_CumulativeChargers() { }

	[CompilerGenerated]
	public LocationBuildingDescription get_Description() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsAlarm() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsHackedSecurityPanel() { }

	[CompilerGenerated]
	public ReferenceMapData<LocationLootNodeDescription, LootNodeData> get_LootNodes() { }

	[CompilerGenerated]
	public ReferenceMapData<LocationRandomCargoDescription, RandomCargoData> get_RandomCargos() { }

	[CompilerGenerated]
	public ReferenceMapData<RandomLootObjectDescription, RandomLootObjectData> get_RandomLootObjects() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ResetEmptyAttempts() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ResetTs() { }

	[CompilerGenerated]
	public SafeClosePanelData get_SafeClosePanel() { }

	[CompilerGenerated]
	public SafeDoorData get_SafeDoor() { }

	[CompilerGenerated]
	public ReferenceMapData<LocationStaticCargoDescription, IPrimitiveData`1<Boolean>> get_StaticCargos() { }

	[CompilerGenerated]
	public ReferenceMapData<StaticLootObjectDescription, IPrimitiveData`1<Boolean>> get_StaticLootObjects() { }

	[CompilerGenerated]
	public ReferenceMapData<LocationNpcDescription, VigilantNpcData> get_VigilantNpcs() { }

}

