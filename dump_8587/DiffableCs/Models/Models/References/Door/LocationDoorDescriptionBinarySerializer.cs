namespace Models.References.Door;

[Extension]
public static class LocationDoorDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadLocationDoorDescription(IBinaryReadStream stream0, ReadOnlyEnum<AchievementDescription> AchievementDescriptionEnum, ReadOnlyEnum<DoorDescription> DoorDescriptionEnum, ReadOnlyEnum<GrandHeistDescription> GrandHeistDescriptionEnum, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<LocationSecurityAlarmDescription> LocationSecurityAlarmDescriptionEnum, ReadOnlyEnum<UnlockStateDescription> UnlockStateDescriptionEnum, out LocationDoorDescription value0) { }

	[Extension]
	public static void WriteLocationDoorDescription(IBinaryWriteStream stream0, LocationDoorDescription value) { }

}

