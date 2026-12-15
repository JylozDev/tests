namespace Models.References.DetentionPoints;

[Extension]
public static class DetentionPointsActionTypeConfigBinarySerializer
{

	[Extension]
	public static bool TryReadDetentionPointsActionTypeConfig(IBinaryReadStream stream0, ReadOnlyEnum<DetentionPointsActionTypeDescription> DetentionPointsActionTypeDescriptionEnum, out DetentionPointsActionTypeConfig value0) { }

	[Extension]
	public static void WriteDetentionPointsActionTypeConfig(IBinaryWriteStream stream0, DetentionPointsActionTypeConfig value) { }

}

