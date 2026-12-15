namespace Models.References.Building;

[Extension]
public static class SecurityAlarmConfigBinarySerializer
{

	[Extension]
	public static bool TryReadSecurityAlarmConfig(IBinaryReadStream stream0, out SecurityAlarmConfig value0) { }

	[Extension]
	public static void WriteSecurityAlarmConfig(IBinaryWriteStream stream0, SecurityAlarmConfig value) { }

}

