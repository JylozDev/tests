namespace Models.References.ClanBattle;

[Extension]
public static class LocationClanBattleTeamZoneDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<BoxColliderDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<LocationEnterPoint> <>9__0_1; //Field offset: 0x10
		public static ItemReadDelegate<BoxColliderDescription> <>9__1_0; //Field offset: 0x18
		public static ItemReadDelegate<LocationEnterPoint> <>9__1_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLocationClanBattleTeamZoneDescription>b__1_0(IBinaryReadStream stream1, out BoxColliderDescription value1) { }

		internal bool <TryReadLocationClanBattleTeamZoneDescription>b__1_1(IBinaryReadStream stream1, out LocationEnterPoint value1) { }

		internal void <WriteLocationClanBattleTeamZoneDescription>b__0_0(IBinaryWriteStream stream1, BoxColliderDescription value1) { }

		internal void <WriteLocationClanBattleTeamZoneDescription>b__0_1(IBinaryWriteStream stream1, LocationEnterPoint value1) { }

	}


	[Extension]
	public static bool TryReadLocationClanBattleTeamZoneDescription(IBinaryReadStream stream0, out LocationClanBattleTeamZoneDescription value0) { }

	[Extension]
	public static void WriteLocationClanBattleTeamZoneDescription(IBinaryWriteStream stream0, LocationClanBattleTeamZoneDescription value) { }

}

