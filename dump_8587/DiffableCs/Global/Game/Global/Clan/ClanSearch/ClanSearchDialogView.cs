namespace Game.Global.Clan.ClanSearch;

public class ClanSearchDialogView : MonoBehaviour
{
	internal enum ActionState : int
	{
		Join = 0,
		SendRequest = 1,
		RequestSent = 2,
		Locked = 3,
		SearchingInProgress = 4,
		Error = 5,
		NoResult = 6,
	}

	private enum ClanCardInfoResultType : int
	{
		HasResult = 0,
		NoResult = 1,
	}

	[CompilerGenerated]
	[Header("Main")]
	[SerializeField]
	private CompositeButtonView <Close>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[Header("Filters")]
	[SerializeField]
	private InputFieldWithErrorView <Name>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <NameFilterSearch>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LoadingView <NameFilterSearchLoading>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private ToggleStateView <ToggleView>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private DropdownView <LanguageFilter>k__BackingField; //Field offset: 0x48
	[SerializeField]
	private StateElementBase _activeParametersFilters; //Field offset: 0x50
	[SerializeField]
	private GameObject _listEmptyContainer; //Field offset: 0x58
	[CompilerGenerated]
	[Header("Content")]
	[SerializeField]
	private Transform <Content>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[Header("ClanInfo")]
	[SerializeField]
	private ClanCardInfoView <ClanCard>k__BackingField; //Field offset: 0x68
	[SerializeField]
	private EnumStateElement<ClanCardInfoResultType> _clanCardInfoResultState; //Field offset: 0x70
	[Header("ActionsPanel")]
	[SerializeField]
	private StateGroup _actionState; //Field offset: 0x78
	[SerializeField]
	private TextMeshProUGUI _description; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <Join>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private CompositeButtonView <SendRequest>k__BackingField; //Field offset: 0x90

	public private ClanCardInfoView ClanCard
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView Close
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform Content
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView Join
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private DropdownView LanguageFilter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private InputFieldWithErrorView Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView NameFilterSearch
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadingView NameFilterSearchLoading
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CompositeButtonView SendRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ToggleStateView ToggleView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanSearchDialogView() { }

	[CompilerGenerated]
	public ClanCardInfoView get_ClanCard() { }

	[CompilerGenerated]
	public CompositeButtonView get_Close() { }

	[CompilerGenerated]
	public Transform get_Content() { }

	[CompilerGenerated]
	public CompositeButtonView get_Join() { }

	[CompilerGenerated]
	public DropdownView get_LanguageFilter() { }

	[CompilerGenerated]
	public InputFieldWithErrorView get_Name() { }

	[CompilerGenerated]
	public CompositeButtonView get_NameFilterSearch() { }

	[CompilerGenerated]
	public LoadingView get_NameFilterSearchLoading() { }

	[CompilerGenerated]
	public CompositeButtonView get_SendRequest() { }

	[CompilerGenerated]
	public ToggleStateView get_ToggleView() { }

	[CompilerGenerated]
	private void set_ClanCard(ClanCardInfoView value) { }

	[CompilerGenerated]
	private void set_Close(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_Content(Transform value) { }

	[CompilerGenerated]
	private void set_Join(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_LanguageFilter(DropdownView value) { }

	[CompilerGenerated]
	private void set_Name(InputFieldWithErrorView value) { }

	[CompilerGenerated]
	private void set_NameFilterSearch(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_NameFilterSearchLoading(LoadingView value) { }

	[CompilerGenerated]
	private void set_SendRequest(CompositeButtonView value) { }

	[CompilerGenerated]
	private void set_ToggleView(ToggleStateView value) { }

	public void SetActionState(ActionState value) { }

	public void SetClanCardInfoResult(bool hasResult) { }

	public void SetDescription(string description) { }

	public void SetListEmpty(bool value) { }

	public void SetParametersFiltersActive(bool active) { }

}

