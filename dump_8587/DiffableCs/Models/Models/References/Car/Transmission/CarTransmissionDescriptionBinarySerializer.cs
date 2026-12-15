namespace Models.References.Car.Transmission;

[Extension]
public static class CarTransmissionDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<CarTransmissionGearDescription> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<CarTransmissionGearDescription> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadCarTransmissionDescription>b__1_0(IBinaryReadStream stream1, out CarTransmissionGearDescription value1) { }

		internal void <WriteCarTransmissionDescription>b__0_0(IBinaryWriteStream stream1, CarTransmissionGearDescription value1) { }

	}


	[Extension]
	public static bool TryReadCarTransmissionDescription(IBinaryReadStream stream0, out CarTransmissionDescription value0) { }

	[Extension]
	public static void WriteCarTransmissionDescription(IBinaryWriteStream stream0, CarTransmissionDescription value) { }

}

