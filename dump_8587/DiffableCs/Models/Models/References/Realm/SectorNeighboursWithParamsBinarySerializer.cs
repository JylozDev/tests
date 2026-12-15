namespace Models.References.Realm;

[Extension]
public static class SectorNeighboursWithParamsBinarySerializer
{

	[Extension]
	public static bool TryReadSectorNeighboursWithParams(IBinaryReadStream stream0, ReadOnlyEnum<SectorDescription> SectorDescriptionEnum, out SectorNeighboursWithParams value0) { }

	[Extension]
	public static void WriteSectorNeighboursWithParams(IBinaryWriteStream stream0, SectorNeighboursWithParams value) { }

}

