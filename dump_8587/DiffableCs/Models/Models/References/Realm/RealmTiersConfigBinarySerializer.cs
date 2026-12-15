namespace Models.References.Realm;

[Extension]
public static class RealmTiersConfigBinarySerializer
{

	[Extension]
	public static bool TryReadRealmTiersConfig(IBinaryReadStream stream0, ReadOnlyEnum<TierDescription> TierDescriptionEnum, out RealmTiersConfig value0) { }

	[Extension]
	public static void WriteRealmTiersConfig(IBinaryWriteStream stream0, RealmTiersConfig value) { }

}

