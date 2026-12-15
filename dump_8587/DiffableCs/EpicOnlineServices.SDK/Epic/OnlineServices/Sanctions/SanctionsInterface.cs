namespace Epic.OnlineServices.Sanctions;

public sealed class SanctionsInterface : Handle
{
	public const int COPYPLAYERSANCTIONBYINDEX_API_LATEST = 1; //Field offset: 0x0
	public const int CREATEPLAYERSANCTIONAPPEAL_API_LATEST = 1; //Field offset: 0x0
	public const int GETPLAYERSANCTIONCOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int PLAYERSANCTION_API_LATEST = 2; //Field offset: 0x0
	public const int QUERYACTIVEPLAYERSANCTIONS_API_LATEST = 2; //Field offset: 0x0

	public SanctionsInterface() { }

	public SanctionsInterface(IntPtr innerHandle) { }

	public Result CopyPlayerSanctionByIndex(ref CopyPlayerSanctionByIndexOptions options, out Nullable<PlayerSanction>& outSanction) { }

	public void CreatePlayerSanctionAppeal(ref CreatePlayerSanctionAppealOptions options, object clientData, CreatePlayerSanctionAppealCallback completionDelegate) { }

	public uint GetPlayerSanctionCount(ref GetPlayerSanctionCountOptions options) { }

	public void QueryActivePlayerSanctions(ref QueryActivePlayerSanctionsOptions options, object clientData, OnQueryActivePlayerSanctionsCallback completionDelegate) { }

}

