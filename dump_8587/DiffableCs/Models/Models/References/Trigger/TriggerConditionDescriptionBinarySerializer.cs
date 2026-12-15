namespace Models.References.Trigger;

[Extension]
public static class TriggerConditionDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadTriggerConditionDescription(IBinaryReadStream stream, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, ReadOnlyEnum<VehicleTypeDescription> VehicleTypeDescriptionEnum, out TriggerConditionDescription value) { }

	[Extension]
	public static void WriteTriggerConditionDescription(IBinaryWriteStream stream, TriggerConditionDescription value) { }

}

