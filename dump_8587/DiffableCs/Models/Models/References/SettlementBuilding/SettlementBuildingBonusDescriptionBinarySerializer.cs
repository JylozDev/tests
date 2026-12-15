namespace Models.References.SettlementBuilding;

[Extension]
public static class SettlementBuildingBonusDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<CargoDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<CargoProductionWorkbenchDescription> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<Single> <>9__0_2; //Field offset: 0x18
		public static ItemWriteDelegate<CargoChargeWorkbenchTypeDescription> <>9__0_3; //Field offset: 0x20
		public static ItemWriteDelegate<Single> <>9__0_4; //Field offset: 0x28
		public static ItemWriteDelegate<CargoWorkbenchTypeDescription> <>9__0_5; //Field offset: 0x30
		public static ItemWriteDelegate<Single> <>9__0_6; //Field offset: 0x38
		public static Func<Func`1<CargoDescription>, CargoDescription> <>9__2_2; //Field offset: 0x40
		public static ItemReadDelegate<Single> <>9__3_1; //Field offset: 0x48
		public static Func<Func`1<CargoProductionWorkbenchDescription>, CargoProductionWorkbenchDescription> <>9__3_3; //Field offset: 0x50
		public static Func<Single, Single> <>9__3_4; //Field offset: 0x58
		public static ItemReadDelegate<Single> <>9__4_1; //Field offset: 0x60
		public static Func<Func`1<CargoChargeWorkbenchTypeDescription>, CargoChargeWorkbenchTypeDescription> <>9__4_3; //Field offset: 0x68
		public static Func<Single, Single> <>9__4_4; //Field offset: 0x70
		public static ItemReadDelegate<Single> <>9__5_1; //Field offset: 0x78
		public static Func<Func`1<CargoWorkbenchTypeDescription>, CargoWorkbenchTypeDescription> <>9__5_3; //Field offset: 0x80
		public static Func<Single, Single> <>9__5_4; //Field offset: 0x88

		private static <>c() { }

		public <>c() { }

		internal CargoDescription <TryReadLazy>b__2_2(Func<CargoDescription> value1) { }

		internal bool <TryReadLazy>b__3_1(IBinaryReadStream stream1, out float value1) { }

		internal CargoProductionWorkbenchDescription <TryReadLazy>b__3_3(Func<CargoProductionWorkbenchDescription> key1) { }

		internal float <TryReadLazy>b__3_4(float value1) { }

		internal bool <TryReadLazy>b__4_1(IBinaryReadStream stream1, out float value1) { }

		internal CargoChargeWorkbenchTypeDescription <TryReadLazy>b__4_3(Func<CargoChargeWorkbenchTypeDescription> key1) { }

		internal float <TryReadLazy>b__4_4(float value1) { }

		internal bool <TryReadLazy>b__5_1(IBinaryReadStream stream1, out float value1) { }

		internal CargoWorkbenchTypeDescription <TryReadLazy>b__5_3(Func<CargoWorkbenchTypeDescription> key1) { }

		internal float <TryReadLazy>b__5_4(float value1) { }

		internal void <WriteSettlementBuildingBonusDescription>b__0_0(IBinaryWriteStream stream1, CargoDescription value1) { }

		internal void <WriteSettlementBuildingBonusDescription>b__0_1(IBinaryWriteStream stream1, CargoProductionWorkbenchDescription key1) { }

		internal void <WriteSettlementBuildingBonusDescription>b__0_2(IBinaryWriteStream stream1, float value1) { }

		internal void <WriteSettlementBuildingBonusDescription>b__0_3(IBinaryWriteStream stream1, CargoChargeWorkbenchTypeDescription key1) { }

		internal void <WriteSettlementBuildingBonusDescription>b__0_4(IBinaryWriteStream stream1, float value1) { }

		internal void <WriteSettlementBuildingBonusDescription>b__0_5(IBinaryWriteStream stream1, CargoWorkbenchTypeDescription key1) { }

		internal void <WriteSettlementBuildingBonusDescription>b__0_6(IBinaryWriteStream stream1, float value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<CargoDescription> CargoDescriptionEnum; //Field offset: 0x10
		public HashSet<Func`1<CargoDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<CargoDescription>& value1) { }

		internal HashSet<CargoDescription> <TryReadLazy>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public ReadOnlyEnum<CargoProductionWorkbenchDescription> CargoProductionWorkbenchDescriptionEnum; //Field offset: 0x10
		public Dictionary<Func`1<CargoProductionWorkbenchDescription>, Single> temp; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<CargoProductionWorkbenchDescription>& key1) { }

		internal Dictionary<CargoProductionWorkbenchDescription, Single> <TryReadLazy>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum; //Field offset: 0x10
		public Dictionary<Func`1<CargoChargeWorkbenchTypeDescription>, Single> temp; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<CargoChargeWorkbenchTypeDescription>& key1) { }

		internal Dictionary<CargoChargeWorkbenchTypeDescription, Single> <TryReadLazy>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		public ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum; //Field offset: 0x10
		public Dictionary<Func`1<CargoWorkbenchTypeDescription>, Single> temp; //Field offset: 0x18

		public <>c__DisplayClass5_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<CargoWorkbenchTypeDescription>& key1) { }

		internal Dictionary<CargoWorkbenchTypeDescription, Single> <TryReadLazy>b__2() { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, out Lazy<HashSet`1<CargoDescription>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<CargoProductionWorkbenchDescription> CargoProductionWorkbenchDescriptionEnum, out Lazy<Dictionary`2<CargoProductionWorkbenchDescription, Single>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum, out Lazy<Dictionary`2<CargoChargeWorkbenchTypeDescription, Single>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, out Lazy<Dictionary`2<CargoWorkbenchTypeDescription, Single>>& value0) { }

	[Extension]
	public static bool TryReadSettlementBuildingBonusDescription(IBinaryReadStream stream0, ReadOnlyEnum<CargoChargeWorkbenchTypeDescription> CargoChargeWorkbenchTypeDescriptionEnum, ReadOnlyEnum<CargoDescription> CargoDescriptionEnum, ReadOnlyEnum<CargoProductionWorkbenchDescription> CargoProductionWorkbenchDescriptionEnum, ReadOnlyEnum<CargoWorkbenchTypeDescription> CargoWorkbenchTypeDescriptionEnum, ReadOnlyEnum<LocationDescription> LocationDescriptionEnum, out SettlementBuildingBonusDescription value0) { }

	[Extension]
	public static void WriteSettlementBuildingBonusDescription(IBinaryWriteStream stream0, SettlementBuildingBonusDescription value) { }

}

