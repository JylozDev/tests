namespace Models.Utils.Extensions;

[Extension]
public static class RealmInfoSourceExtensions
{

	[Extension]
	public static bool TryReadRealmInfoSource(IBinaryReadStream stream, out RealmInfoSource value) { }

	[Extension]
	public static void WriteRealmInfoSource(IBinaryWriteStream stream, RealmInfoSource value) { }

}

