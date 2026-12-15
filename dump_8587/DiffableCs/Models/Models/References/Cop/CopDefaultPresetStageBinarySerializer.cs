namespace Models.References.Cop;

[Extension]
public static class CopDefaultPresetStageBinarySerializer
{

	[Extension]
	public static bool TryReadCopDefaultPresetStage(IBinaryReadStream stream0, ReadOnlyEnum<CopPresetDescription> CopPresetDescriptionEnum, out CopDefaultPresetStage value0) { }

	[Extension]
	public static void WriteCopDefaultPresetStage(IBinaryWriteStream stream0, CopDefaultPresetStage value) { }

}

