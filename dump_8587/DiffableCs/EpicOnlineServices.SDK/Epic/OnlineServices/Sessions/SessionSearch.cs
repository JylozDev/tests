namespace Epic.OnlineServices.Sessions;

public sealed class SessionSearch : Handle
{

	public SessionSearch() { }

	public SessionSearch(IntPtr innerHandle) { }

	public Result CopySearchResultByIndex(ref SessionSearchCopySearchResultByIndexOptions options, out SessionDetails outSessionHandle) { }

	public void Find(ref SessionSearchFindOptions options, object clientData, SessionSearchOnFindCallback completionDelegate) { }

	public uint GetSearchResultCount(ref SessionSearchGetSearchResultCountOptions options) { }

	public void Release() { }

	public Result RemoveParameter(ref SessionSearchRemoveParameterOptions options) { }

	public Result SetMaxResults(ref SessionSearchSetMaxResultsOptions options) { }

	public Result SetParameter(ref SessionSearchSetParameterOptions options) { }

	public Result SetSessionId(ref SessionSearchSetSessionIdOptions options) { }

	public Result SetTargetUserId(ref SessionSearchSetTargetUserIdOptions options) { }

}

