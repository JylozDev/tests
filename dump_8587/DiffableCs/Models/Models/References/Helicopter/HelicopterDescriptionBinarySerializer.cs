namespace Models.References.Helicopter;

[Extension]
public static class HelicopterDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public Func<VehicleSeatsDescription> temp; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal VehicleSeatsDescription <TryReadLazy>b__0() { }

	}


	[Extension]
	public static bool TryReadHelicopterDescription(IBinaryReadStream stream0, ReadOnlyEnum<HelicopterChassisDescription> HelicopterChassisDescriptionEnum, ReadOnlyEnum<HelicopterHandlingDescription> HelicopterHandlingDescriptionEnum, ReadOnlyEnum<HelicopterInteractionPointsDescription> HelicopterInteractionPointsDescriptionEnum, ReadOnlyEnum<HelicopterPhysicsDescription> HelicopterPhysicsDescriptionEnum, ReadOnlyEnum<HelicopterRotorsDescription> HelicopterRotorsDescriptionEnum, ReadOnlyEnum<HelicopterSlotDescription> HelicopterSlotDescriptionEnum, ReadOnlyEnum<HelicopterWheelsBaseDescription> HelicopterWheelsBaseDescriptionEnum, ReadOnlyEnum<VehicleCollidersDescription> VehicleCollidersDescriptionEnum, ReadOnlyEnum<VehicleDrownPointsDescription> VehicleDrownPointsDescriptionEnum, ReadOnlyEnum<VehicleEngineDescription> VehicleEngineDescriptionEnum, ReadOnlyEnum<VehicleInteractDescription> VehicleInteractDescriptionEnum, ReadOnlyEnum<VehicleSeatsDescription> VehicleSeatsDescriptionEnum, ReadOnlyEnum<VehicleSuspensionDescription> VehicleSuspensionDescriptionEnum, out HelicopterDescription value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<VehicleSeatsDescription> VehicleSeatsDescriptionEnum, out Lazy<VehicleSeatsDescription>& value0) { }

	[Extension]
	public static void WriteHelicopterDescription(IBinaryWriteStream stream0, HelicopterDescription value) { }

}

