namespace Models.References.Realm;

public static class RealmId
{
	public const int Offset = 1000; //Field offset: 0x0
	public const int Empty = 999; //Field offset: 0x0
	public const int MinValue = 999; //Field offset: 0x0
	public const int MaxValue = 2147483647; //Field offset: 0x0

	public static bool IsEmpty(int realmId) { }

	public static bool Validate(int realmId) { }

}

