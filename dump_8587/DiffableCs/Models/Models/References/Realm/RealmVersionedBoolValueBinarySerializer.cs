namespace Models.References.Realm;

[Extension]
public static class RealmVersionedBoolValueBinarySerializer
{

	[Extension]
	public static bool TryReadRealmVersionedBoolValue(IBinaryReadStream stream0, out RealmVersionedBoolValue value0) { }

	[Extension]
	public static void WriteRealmVersionedBoolValue(IBinaryWriteStream stream0, RealmVersionedBoolValue value) { }

}

