namespace Game.Global.Clan.ClanSearch;

public class ClanSearchDialogModel : ScreenModel
{
	private readonly List<ClanPreviewModel> _fullPreviewModels; //Field offset: 0x18
	private readonly Dictionary<String, ClanPreviewModel> _previewModels; //Field offset: 0x20
	[CompilerGenerated]
	private bool <NeedRedrawList>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <NeedSelectClanId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <SelectedClanId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <IsRequestingClanList>k__BackingField; //Field offset: 0x40
	private ByParameters _lastParametersFilter; //Field offset: 0x48
	private ClanSearchFilter _filter; //Field offset: 0x50
	[CompilerGenerated]
	private string <FilterName>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <IsSearching>k__BackingField; //Field offset: 0x60

	public string FilterName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyList<ClanPreviewModel> FullPreviewModels
	{
		 get { } //Length: 5
	}

	public bool IsRequestingClanList
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsSearching
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool NeedRedrawList
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string NeedSelectClanId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IReadOnlyDictionary<String, ClanPreviewModel> PreviewModels
	{
		 get { } //Length: 5
	}

	public string SelectedClanId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ClanSearchDialogModel() { }

	public void ClearAllFilters() { }

	[CompilerGenerated]
	public string get_FilterName() { }

	public IReadOnlyList<ClanPreviewModel> get_FullPreviewModels() { }

	[CompilerGenerated]
	public bool get_IsRequestingClanList() { }

	[CompilerGenerated]
	public bool get_IsSearching() { }

	[CompilerGenerated]
	public bool get_NeedRedrawList() { }

	[CompilerGenerated]
	public string get_NeedSelectClanId() { }

	public IReadOnlyDictionary<String, ClanPreviewModel> get_PreviewModels() { }

	[CompilerGenerated]
	public string get_SelectedClanId() { }

	[CompilerGenerated]
	public void set_FilterName(string value) { }

	[CompilerGenerated]
	public void set_IsRequestingClanList(bool value) { }

	[CompilerGenerated]
	public void set_IsSearching(bool value) { }

	[CompilerGenerated]
	public void set_NeedRedrawList(bool value) { }

	[CompilerGenerated]
	public void set_NeedSelectClanId(string value) { }

	[CompilerGenerated]
	public void set_SelectedClanId(string value) { }

	public void SetFullPreviews(IEnumerable<ClanPreviewModel> models) { }

	public void SetPreviewsWithFilter(ClanSearchFilter filter, IEnumerable<ClanPreviewModel> previews) { }

	public bool TryGetFilter(out ClanSearchFilter filter) { }

	public bool TryGetLastParametersFilter(out ByParameters filter) { }

}

