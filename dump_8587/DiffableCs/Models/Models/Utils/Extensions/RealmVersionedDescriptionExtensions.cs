namespace Models.Utils.Extensions;

[Extension]
public static class RealmVersionedDescriptionExtensions
{

	private static TValue GetDescriptionByVersion(TValue[] realmVersionedValues, RealmVersion realmVersion) { }

	[Extension]
	public static TValue GetValueByVersion(RealmVersionedValues<TValue> realmVersionedValues, RealmVersion realmVersion) { }

}

