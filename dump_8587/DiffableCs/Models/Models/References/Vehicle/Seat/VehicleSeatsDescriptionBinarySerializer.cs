namespace Models.References.Vehicle.Seat;

[Extension]
public static class VehicleSeatsDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<VehicleSeatSlotDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<VehicleSeatDescription> <>9__0_1; //Field offset: 0x10
		public static ItemReadDelegate<VehicleSeatDescription> <>9__2_1; //Field offset: 0x18
		public static Func<Func`1<VehicleSeatSlotDescription>, VehicleSeatSlotDescription> <>9__2_3; //Field offset: 0x20
		public static Func<VehicleSeatDescription, VehicleSeatDescription> <>9__2_4; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLazy>b__2_1(IBinaryReadStream stream1, out VehicleSeatDescription value1) { }

		internal VehicleSeatSlotDescription <TryReadLazy>b__2_3(Func<VehicleSeatSlotDescription> key1) { }

		internal VehicleSeatDescription <TryReadLazy>b__2_4(VehicleSeatDescription value1) { }

		internal void <WriteVehicleSeatsDescription>b__0_0(IBinaryWriteStream stream1, VehicleSeatSlotDescription key1) { }

		internal void <WriteVehicleSeatsDescription>b__0_1(IBinaryWriteStream stream1, VehicleSeatDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<VehicleSeatSlotDescription> VehicleSeatSlotDescriptionEnum; //Field offset: 0x10
		public Dictionary<Func`1<VehicleSeatSlotDescription>, VehicleSeatDescription> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<VehicleSeatSlotDescription>& key1) { }

		internal Dictionary<VehicleSeatSlotDescription, VehicleSeatDescription> <TryReadLazy>b__2() { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<VehicleSeatSlotDescription> VehicleSeatSlotDescriptionEnum, out Lazy<Dictionary`2<VehicleSeatSlotDescription, VehicleSeatDescription>>& value0) { }

	[Extension]
	public static bool TryReadVehicleSeatsDescription(IBinaryReadStream stream0, ReadOnlyEnum<VehicleSeatSlotDescription> VehicleSeatSlotDescriptionEnum, ReadOnlyEnum<VehicleSeatTypeDescription> VehicleSeatTypeDescriptionEnum, out VehicleSeatsDescription value0) { }

	[Extension]
	public static void WriteVehicleSeatsDescription(IBinaryWriteStream stream0, VehicleSeatsDescription value) { }

}

