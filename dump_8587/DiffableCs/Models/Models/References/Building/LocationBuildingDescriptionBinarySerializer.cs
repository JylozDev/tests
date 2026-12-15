namespace Models.References.Building;

[Extension]
public static class LocationBuildingDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<OBB> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<OrientedPoint> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<LocationContainerDescription> <>9__0_2; //Field offset: 0x18
		public static ItemWriteDelegate<LocationDoorDescription> <>9__0_3; //Field offset: 0x20
		public static ItemWriteDelegate<KinematicObjectsControllerEntityDescription> <>9__0_4; //Field offset: 0x28
		public static ItemWriteDelegate<BreakableColliderSetDescription> <>9__0_5; //Field offset: 0x30
		public static ItemWriteDelegate<RandomLootObjectDescription> <>9__0_6; //Field offset: 0x38
		public static ItemWriteDelegate<StaticLootObjectDescription> <>9__0_7; //Field offset: 0x40
		public static ItemWriteDelegate<LocationCameraDescription> <>9__0_8; //Field offset: 0x48
		public static ItemWriteDelegate<LocationHideObjectDescription> <>9__0_9; //Field offset: 0x50
		public static ItemWriteDelegate<LocationNpcDescription> <>9__0_10; //Field offset: 0x58
		public static ItemWriteDelegate<LocationLootNodeDescription> <>9__0_11; //Field offset: 0x60
		public static ItemWriteDelegate<LocationBuildingGroupLootDescription> <>9__0_12; //Field offset: 0x68
		public static ItemWriteDelegate<LocationCopEquipBoxDescription> <>9__0_13; //Field offset: 0x70
		public static ItemWriteDelegate<LocationStaticCargoDescription> <>9__0_14; //Field offset: 0x78
		public static ItemWriteDelegate<LocationRandomCargoDescription> <>9__0_15; //Field offset: 0x80
		public static ItemWriteDelegate<LocationCumulativeChargerDescription> <>9__0_16; //Field offset: 0x88
		public static ItemWriteDelegate<LocationAccessEntityDescription> <>9__0_17; //Field offset: 0x90
		public static ItemWriteDelegate<Int32> <>9__0_18; //Field offset: 0x98
		public static ItemWriteDelegate<LocationAccessEntityDescription> <>9__0_19; //Field offset: 0xA0
		public static ItemReadDelegate<OBB> <>9__1_0; //Field offset: 0xA8
		public static ItemReadDelegate<OrientedPoint> <>9__1_1; //Field offset: 0xB0
		public static ItemReadDelegate<LocationCopEquipBoxDescription> <>9__1_7; //Field offset: 0xB8
		public static ItemReadDelegate<LocationRandomCargoDescription> <>9__1_9; //Field offset: 0xC0
		public static Func<Func`1<LocationContainerDescription>, LocationContainerDescription> <>9__2_2; //Field offset: 0xC8
		public static Func<Func`1<LocationDoorDescription>, LocationDoorDescription> <>9__3_2; //Field offset: 0xD0
		public static Func<Func`1<KinematicObjectsControllerEntityDescription>, KinematicObjectsControllerEntityDescription> <>9__4_2; //Field offset: 0xD8
		public static Func<Func`1<BreakableColliderSetDescription>, BreakableColliderSetDescription> <>9__5_2; //Field offset: 0xE0
		public static Func<Func`1<LocationHideObjectDescription>, LocationHideObjectDescription> <>9__6_2; //Field offset: 0xE8
		public static Func<LocationBuildingGroupLootDescription, LocationBuildingGroupLootDescription> <>9__7_2; //Field offset: 0xF0
		public static ItemReadDelegate<Int32> <>9__8_0; //Field offset: 0xF8
		public static Func<Int32, Int32> <>9__8_3; //Field offset: 0x100
		public static Func<Func`1<LocationAccessEntityDescription>, LocationAccessEntityDescription> <>9__8_4; //Field offset: 0x108

		private static <>c() { }

		public <>c() { }

		internal LocationContainerDescription <TryReadLazy>b__2_2(Func<LocationContainerDescription> value1) { }

		internal LocationDoorDescription <TryReadLazy>b__3_2(Func<LocationDoorDescription> value1) { }

		internal KinematicObjectsControllerEntityDescription <TryReadLazy>b__4_2(Func<KinematicObjectsControllerEntityDescription> value1) { }

		internal BreakableColliderSetDescription <TryReadLazy>b__5_2(Func<BreakableColliderSetDescription> value1) { }

		internal LocationHideObjectDescription <TryReadLazy>b__6_2(Func<LocationHideObjectDescription> value1) { }

		internal LocationBuildingGroupLootDescription <TryReadLazy>b__7_2(LocationBuildingGroupLootDescription value1) { }

		internal bool <TryReadLazy>b__8_0(IBinaryReadStream stream1, out int key1) { }

		internal int <TryReadLazy>b__8_3(int key1) { }

		internal LocationAccessEntityDescription <TryReadLazy>b__8_4(Func<LocationAccessEntityDescription> value1) { }

		internal bool <TryReadLocationBuildingDescription>b__1_0(IBinaryReadStream stream1, out OBB value1) { }

		internal bool <TryReadLocationBuildingDescription>b__1_1(IBinaryReadStream stream1, out OrientedPoint value1) { }

		internal bool <TryReadLocationBuildingDescription>b__1_7(IBinaryReadStream stream1, out LocationCopEquipBoxDescription value1) { }

		internal bool <TryReadLocationBuildingDescription>b__1_9(IBinaryReadStream stream1, out LocationRandomCargoDescription value1) { }

		internal void <WriteLocationBuildingDescription>b__0_0(IBinaryWriteStream stream1, OBB value1) { }

		internal void <WriteLocationBuildingDescription>b__0_1(IBinaryWriteStream stream1, OrientedPoint value1) { }

		internal void <WriteLocationBuildingDescription>b__0_10(IBinaryWriteStream stream1, LocationNpcDescription value1) { }

		internal void <WriteLocationBuildingDescription>b__0_11(IBinaryWriteStream stream1, LocationLootNodeDescription value1) { }

		internal void <WriteLocationBuildingDescription>b__0_12(IBinaryWriteStream stream1, LocationBuildingGroupLootDescription value1) { }

		internal void <WriteLocationBuildingDescription>b__0_13(IBinaryWriteStream stream1, LocationCopEquipBoxDescription value1) { }

		internal void <WriteLocationBuildingDescription>b__0_14(IBinaryWriteStream stream1, LocationStaticCargoDescription value1) { }

		internal void <WriteLocationBuildingDescription>b__0_15(IBinaryWriteStream stream1, LocationRandomCargoDescription value1) { }

		internal void <WriteLocationBuildingDescription>b__0_16(IBinaryWriteStream stream1, LocationCumulativeChargerDescription value1) { }

		internal void <WriteLocationBuildingDescription>b__0_17(IBinaryWriteStream stream1, LocationAccessEntityDescription value1) { }

		internal void <WriteLocationBuildingDescription>b__0_18(IBinaryWriteStream stream1, int key1) { }

		internal void <WriteLocationBuildingDescription>b__0_19(IBinaryWriteStream stream1, LocationAccessEntityDescription value1) { }

		internal void <WriteLocationBuildingDescription>b__0_2(IBinaryWriteStream stream1, LocationContainerDescription value1) { }

		internal void <WriteLocationBuildingDescription>b__0_3(IBinaryWriteStream stream1, LocationDoorDescription value1) { }

		internal void <WriteLocationBuildingDescription>b__0_4(IBinaryWriteStream stream1, KinematicObjectsControllerEntityDescription value1) { }

		internal void <WriteLocationBuildingDescription>b__0_5(IBinaryWriteStream stream1, BreakableColliderSetDescription value1) { }

		internal void <WriteLocationBuildingDescription>b__0_6(IBinaryWriteStream stream1, RandomLootObjectDescription value1) { }

		internal void <WriteLocationBuildingDescription>b__0_7(IBinaryWriteStream stream1, StaticLootObjectDescription value1) { }

		internal void <WriteLocationBuildingDescription>b__0_8(IBinaryWriteStream stream1, LocationCameraDescription value1) { }

		internal void <WriteLocationBuildingDescription>b__0_9(IBinaryWriteStream stream1, LocationHideObjectDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ReadOnlyEnum<LocationSecurityAlarmDescription> LocationSecurityAlarmDescriptionEnum; //Field offset: 0x10
		public ReadOnlyEnum<LootObjectItemDescription> LootObjectItemDescriptionEnum; //Field offset: 0x18
		public ReadOnlyEnum<PhysicsCameraDescription> PhysicsCameraDescriptionEnum; //Field offset: 0x20
		public ReadOnlyEnum<NPCDescription> NPCDescriptionEnum; //Field offset: 0x28
		public ReadOnlyEnum<TraderInventoryDescription> TraderInventoryDescriptionEnum; //Field offset: 0x30
		public ReadOnlyEnum<VigilantNpcDescription> VigilantNpcDescriptionEnum; //Field offset: 0x38
		public ReadOnlyEnum<LootNodeDescription> LootNodeDescriptionEnum; //Field offset: 0x40
		public ReadOnlyEnum<LootNodeLootDescription> LootNodeLootDescriptionEnum; //Field offset: 0x48
		public ReadOnlyEnum<CargoDescription> CargoDescriptionEnum; //Field offset: 0x50
		public ReadOnlyEnum<CumulativeChargerDescription> CumulativeChargerDescriptionEnum; //Field offset: 0x58
		public ReadOnlyEnum<AccessEntityDescription> AccessEntityDescriptionEnum; //Field offset: 0x60

		public <>c__DisplayClass1_0() { }

		internal bool <TryReadLocationBuildingDescription>b__10(IBinaryReadStream stream1, out LocationCumulativeChargerDescription value1) { }

		internal bool <TryReadLocationBuildingDescription>b__11(IBinaryReadStream stream1, out LocationAccessEntityDescription value1) { }

		internal bool <TryReadLocationBuildingDescription>b__2(IBinaryReadStream stream1, out RandomLootObjectDescription value1) { }

		internal bool <TryReadLocationBuildingDescription>b__3(IBinaryReadStream stream1, out StaticLootObjectDescription value1) { }

		internal bool <TryReadLocationBuildingDescription>b__4(IBinaryReadStream stream1, out LocationCameraDescription value1) { }

		internal bool <TryReadLocationBuildingDescription>b__5(IBinaryReadStream stream1, out LocationNpcDescription value1) { }

		internal bool <TryReadLocationBuildingDescription>b__6(IBinaryReadStream stream1, out LocationLootNodeDescription value1) { }

		internal bool <TryReadLocationBuildingDescription>b__8(IBinaryReadStream stream1, out LocationStaticCargoDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<LocationContainerDescription> LocationContainerDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<LocationContainerDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<LocationContainerDescription>& value1) { }

		internal IReadOnlyList<LocationContainerDescription> <TryReadLazy>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public ReadOnlyEnum<LocationDoorDescription> LocationDoorDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<LocationDoorDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<LocationDoorDescription>& value1) { }

		internal IReadOnlyList<LocationDoorDescription> <TryReadLazy>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public ReadOnlyEnum<KinematicObjectsControllerEntityDescription> KinematicObjectsControllerEntityDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<KinematicObjectsControllerEntityDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<KinematicObjectsControllerEntityDescription>& value1) { }

		internal IReadOnlyList<KinematicObjectsControllerEntityDescription> <TryReadLazy>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public ReadOnlyEnum<BreakableColliderSetDescription> BreakableColliderSetDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<BreakableColliderSetDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<BreakableColliderSetDescription>& value1) { }

		internal IReadOnlyList<BreakableColliderSetDescription> <TryReadLazy>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		public ReadOnlyEnum<LocationHideObjectDescription> LocationHideObjectDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<LocationHideObjectDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<LocationHideObjectDescription>& value1) { }

		internal IReadOnlyList<LocationHideObjectDescription> <TryReadLazy>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public ReadOnlyEnum<LocationContainerDescription> LocationContainerDescriptionEnum; //Field offset: 0x10
		public ReadOnlyEnum<LocationLootNodeDescription> LocationLootNodeDescriptionEnum; //Field offset: 0x18
		public IReadOnlyList<LocationBuildingGroupLootDescription> temp; //Field offset: 0x20

		public <>c__DisplayClass7_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out LocationBuildingGroupLootDescription value1) { }

		internal IReadOnlyList<LocationBuildingGroupLootDescription> <TryReadLazy>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public ReadOnlyEnum<LocationAccessEntityDescription> LocationAccessEntityDescriptionEnum; //Field offset: 0x10
		public IReadOnlyDictionary<Int32, Func`1<LocationAccessEntityDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass8_0() { }

		internal bool <TryReadLazy>b__1(IBinaryReadStream stream1, out Func<LocationAccessEntityDescription>& value1) { }

		internal IReadOnlyDictionary<Int32, LocationAccessEntityDescription> <TryReadLazy>b__2() { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<LocationContainerDescription> LocationContainerDescriptionEnum, out Lazy<IReadOnlyList`1<LocationContainerDescription>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<LocationDoorDescription> LocationDoorDescriptionEnum, out Lazy<IReadOnlyList`1<LocationDoorDescription>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<KinematicObjectsControllerEntityDescription> KinematicObjectsControllerEntityDescriptionEnum, out Lazy<IReadOnlyList`1<KinematicObjectsControllerEntityDescription>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<BreakableColliderSetDescription> BreakableColliderSetDescriptionEnum, out Lazy<IReadOnlyList`1<BreakableColliderSetDescription>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<LocationHideObjectDescription> LocationHideObjectDescriptionEnum, out Lazy<IReadOnlyList`1<LocationHideObjectDescription>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<LocationContainerDescription> LocationContainerDescriptionEnum, ReadOnlyEnum<LocationLootNodeDescription> LocationLootNodeDescriptionEnum, out Lazy<IReadOnlyList`1<LocationBuildingGroupLootDescription>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<LocationAccessEntityDescription> LocationAccessEntityDescriptionEnum, out Lazy<IReadOnlyDictionary`2<Int32, LocationAccessEntityDescription>>& value0) { }

	[Extension]
	public static bool TryReadLocationBuildingDescription(IBinaryReadStream stream0, ReadOnlyEnum<AccessEntityDescription> AccessEntityDescriptionEnum, ReadOnlyEnum<BreakableColliderSetDescription> BreakableColliderSetDescriptionEnum, ReadOnlyEnum<BuildingTypeDescription> BuildingTypeDescriptionEnum, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, ReadOnlyEnum<CumulativeChargerDescription> CumulativeChargerDescriptionEnum, ReadOnlyEnum<KinematicObjectsControllerEntityDescription> KinematicObjectsControllerEntityDescriptionEnum, ReadOnlyEnum<LocationContainerDescription> LocationContainerDescriptionEnum, ReadOnlyEnum<LocationDoorDescription> LocationDoorDescriptionEnum, ReadOnlyEnum<LocationHideObjectDescription> LocationHideObjectDescriptionEnum, ReadOnlyEnum<LocationPanelDescription> LocationPanelDescriptionEnum, ReadOnlyEnum<LocationSecurityAlarmDescription> LocationSecurityAlarmDescriptionEnum, ReadOnlyEnum<LootNodeDescription> LootNodeDescriptionEnum, ReadOnlyEnum<LootNodeLootDescription> LootNodeLootDescriptionEnum, ReadOnlyEnum<LootObjectItemDescription> LootObjectItemDescriptionEnum, ReadOnlyEnum<NPCDescription> NPCDescriptionEnum, ReadOnlyEnum<PhysicsCameraDescription> PhysicsCameraDescriptionEnum, ReadOnlyEnum<TraderInventoryDescription> TraderInventoryDescriptionEnum, ReadOnlyEnum<VigilantNpcDescription> VigilantNpcDescriptionEnum, out LocationBuildingDescription value0) { }

	[Extension]
	public static void WriteLocationBuildingDescription(IBinaryWriteStream stream0, LocationBuildingDescription value) { }

}

