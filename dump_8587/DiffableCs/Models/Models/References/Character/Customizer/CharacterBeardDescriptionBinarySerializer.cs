namespace Models.References.Character.Customizer;

[Extension]
public static class CharacterBeardDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadCharacterBeardDescription(IBinaryReadStream stream0, ReadOnlyEnum<CharacterSexDescription> CharacterSexDescriptionEnum, out CharacterBeardDescription value0) { }

	[Extension]
	public static void WriteCharacterBeardDescription(IBinaryWriteStream stream0, CharacterBeardDescription value) { }

}

