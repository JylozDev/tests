namespace Models.References.Builder;

[Extension]
public static class CompoundWallDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<OBB> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<CompoundWallDoorSlotDescription> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<PlotDoorDescription> <>9__0_2; //Field offset: 0x18
		public static ItemWriteDelegate<KinematicObjectsControllerDescription> <>9__0_3; //Field offset: 0x20
		public static ItemWriteDelegate<DamageZoneDescription> <>9__0_4; //Field offset: 0x28
		public static ItemReadDelegate<OBB> <>9__1_0; //Field offset: 0x30
		public static Func<Func`1<CompoundWallDoorSlotDescription>, CompoundWallDoorSlotDescription> <>9__2_3; //Field offset: 0x38
		public static Func<PlotDoorDescription, PlotDoorDescription> <>9__2_4; //Field offset: 0x40
		public static Func<KinematicObjectsControllerDescription, KinematicObjectsControllerDescription> <>9__3_2; //Field offset: 0x48

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadCompoundWallDescription>b__1_0(IBinaryReadStream stream1, out OBB value1) { }

		internal CompoundWallDoorSlotDescription <TryReadLazy>b__2_3(Func<CompoundWallDoorSlotDescription> key1) { }

		internal PlotDoorDescription <TryReadLazy>b__2_4(PlotDoorDescription value1) { }

		internal KinematicObjectsControllerDescription <TryReadLazy>b__3_2(KinematicObjectsControllerDescription value1) { }

		internal void <WriteCompoundWallDescription>b__0_0(IBinaryWriteStream stream1, OBB value1) { }

		internal void <WriteCompoundWallDescription>b__0_1(IBinaryWriteStream stream1, CompoundWallDoorSlotDescription key1) { }

		internal void <WriteCompoundWallDescription>b__0_2(IBinaryWriteStream stream1, PlotDoorDescription value1) { }

		internal void <WriteCompoundWallDescription>b__0_3(IBinaryWriteStream stream1, KinematicObjectsControllerDescription value1) { }

		internal void <WriteCompoundWallDescription>b__0_4(IBinaryWriteStream stream1, DamageZoneDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ReadOnlyEnum<DamageZoneEffectDescription> DamageZoneEffectDescriptionEnum; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal bool <TryReadCompoundWallDescription>b__1(IBinaryReadStream stream1, out DamageZoneDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<CompoundWallDoorSlotDescription> CompoundWallDoorSlotDescriptionEnum; //Field offset: 0x10
		public ReadOnlyEnum<DoorDescription> DoorDescriptionEnum; //Field offset: 0x18
		public IReadOnlyDictionary<Func`1<CompoundWallDoorSlotDescription>, PlotDoorDescription> temp; //Field offset: 0x20

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<CompoundWallDoorSlotDescription>& key1) { }

		internal bool <TryReadLazy>b__1(IBinaryReadStream stream1, out PlotDoorDescription value1) { }

		internal IReadOnlyDictionary<CompoundWallDoorSlotDescription, PlotDoorDescription> <TryReadLazy>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public ReadOnlyEnum<DamageZoneEffectDescription> DamageZoneEffectDescriptionEnum; //Field offset: 0x10
		public ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum; //Field offset: 0x18
		public IReadOnlyList<KinematicObjectsControllerDescription> temp; //Field offset: 0x20

		public <>c__DisplayClass3_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out KinematicObjectsControllerDescription value1) { }

		internal IReadOnlyList<KinematicObjectsControllerDescription> <TryReadLazy>b__1() { }

	}


	[Extension]
	public static bool TryReadCompoundWallDescription(IBinaryReadStream stream0, ReadOnlyEnum<CompoundWallDoorSlotDescription> CompoundWallDoorSlotDescriptionEnum, ReadOnlyEnum<DamageZoneEffectDescription> DamageZoneEffectDescriptionEnum, ReadOnlyEnum<DoorDescription> DoorDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, ReadOnlyEnum<PlotBuildingDefenseSettingsDescription> PlotBuildingDefenseSettingsDescriptionEnum, out CompoundWallDescription value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<CompoundWallDoorSlotDescription> CompoundWallDoorSlotDescriptionEnum, ReadOnlyEnum<DoorDescription> DoorDescriptionEnum, out Lazy<IReadOnlyDictionary`2<CompoundWallDoorSlotDescription, PlotDoorDescription>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<DamageZoneEffectDescription> DamageZoneEffectDescriptionEnum, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, out Lazy<IReadOnlyList`1<KinematicObjectsControllerDescription>>& value0) { }

	[Extension]
	public static void WriteCompoundWallDescription(IBinaryWriteStream stream0, CompoundWallDescription value) { }

}

