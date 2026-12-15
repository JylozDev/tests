namespace Game.Battle.Map;

public class MapEventPanelView : MonoBehaviour
{
	private enum State : int
	{
		Empty = 0,
		InProgress = 1,
	}

	[SerializeField]
	private LocalizeStringEvent _noEventDescription; //Field offset: 0x20
	[SerializeField]
	private LocalizeStringEvent _eventNameText; //Field offset: 0x28
	[SerializeField]
	private LocalizeStringEvent _eventDescriptionText; //Field offset: 0x30
	[SerializeField]
	private TMP_Text _eventDescriptionTMPText; //Field offset: 0x38
	[SerializeField]
	private TextMeshProUGUI _eventTimerText; //Field offset: 0x40
	[SerializeField]
	private StateGroup _eventState; //Field offset: 0x48
	[SerializeField]
	private List<GameObject> _eventPanels; //Field offset: 0x50
	private LocalizedString _eventDescriptionAdditiveParam; //Field offset: 0x58

	public MapEventPanelView() { }

	public void AddEventDescriptionAdditiveParam(LocalizedString eventDescriptionAdditiveParam) { }

	private void ApplyStateToSkipItOnAwake() { }

	private void Awake() { }

	private void OnDestroy() { }

	public void SetEventDescription(LocalizedString eventName, LocalizedString eventDescription) { }

	private void SetEventPanelsActive(bool isActive) { }

	public void SetNoEventDescription(LocalizedString noEventDescription) { }

	public void SetVisible(bool isVisible) { }

	private void TryUpdateEventDescriptionWithLocalizedParam(string arg0) { }

	public void UpdateTimer(long time) { }

}

