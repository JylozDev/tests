namespace Epic.OnlineServices.Lobby;

public sealed class LobbySearch : Handle
{

	public LobbySearch() { }

	public LobbySearch(IntPtr innerHandle) { }

	public Result CopySearchResultByIndex(ref LobbySearchCopySearchResultByIndexOptions options, out LobbyDetails outLobbyDetailsHandle) { }

	public void Find(ref LobbySearchFindOptions options, object clientData, LobbySearchOnFindCallback completionDelegate) { }

	public uint GetSearchResultCount(ref LobbySearchGetSearchResultCountOptions options) { }

	public void Release() { }

	public Result RemoveParameter(ref LobbySearchRemoveParameterOptions options) { }

	public Result SetLobbyId(ref LobbySearchSetLobbyIdOptions options) { }

	public Result SetMaxResults(ref LobbySearchSetMaxResultsOptions options) { }

	public Result SetParameter(ref LobbySearchSetParameterOptions options) { }

	public Result SetTargetUserId(ref LobbySearchSetTargetUserIdOptions options) { }

}

