namespace Models.References.Realm;

[BinarySerializable]
public class RealmParams
{
	[CompilerGenerated]
	private readonly int <UsersLimit>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <Lifetime>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <RecommendedUsersCount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <RecommendedLifetime>k__BackingField; //Field offset: 0x28

	public long Lifetime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long RecommendedLifetime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int RecommendedUsersCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int UsersLimit
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public RealmParams(int usersLimit, long lifetime, int recommendedUsersCount, long recommendedLifetime) { }

	[CompilerGenerated]
	public long get_Lifetime() { }

	[CompilerGenerated]
	public long get_RecommendedLifetime() { }

	[CompilerGenerated]
	public int get_RecommendedUsersCount() { }

	[CompilerGenerated]
	public int get_UsersLimit() { }

	public static RealmParams New(int usersLimit, long lifetime, int recommendedUsersCount, long recommendedLifetime) { }

}

