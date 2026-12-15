namespace Models.References.Trigger;

[Extension]
public static class TriggerDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadTriggerDescription(IBinaryReadStream stream0, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, ReadOnlyEnum<VehicleTypeDescription> VehicleTypeDescriptionEnum, out TriggerDescription value0) { }

	[Extension]
	public static void WriteTriggerDescription(IBinaryWriteStream stream0, TriggerDescription value) { }

}

