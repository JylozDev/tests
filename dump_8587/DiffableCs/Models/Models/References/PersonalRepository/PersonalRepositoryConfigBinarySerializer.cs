namespace Models.References.PersonalRepository;

[Extension]
public static class PersonalRepositoryConfigBinarySerializer
{

	[Extension]
	public static bool TryReadPersonalRepositoryConfig(IBinaryReadStream stream0, out PersonalRepositoryConfig value0) { }

	[Extension]
	public static void WritePersonalRepositoryConfig(IBinaryWriteStream stream0, PersonalRepositoryConfig value) { }

}

