namespace Game.Global.UI.Quests;

public class QuestEventView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <HideEvent>d__22 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public QuestEventView <>4__this; //Field offset: 0x20

		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <HideEvent>d__22(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private Coroutine _hideEventCoroutine; //Field offset: 0x20
	private LocalizedString _eventDescriptionAdditiveParam; //Field offset: 0x28
	private int _progress; //Field offset: 0x30
	private int _maxProgress; //Field offset: 0x34
	private int _progressPopup; //Field offset: 0x38
	private long _timeLeft; //Field offset: 0x40
	[Header("Event")]
	[SerializeField]
	private GameObject _eventObject; //Field offset: 0x48
	[SerializeField]
	private QuestTouchGroupButton _eventTouchGroupButton; //Field offset: 0x50
	[SerializeField]
	private TweenGroup _eventShownTweenGroup; //Field offset: 0x58
	[SerializeField]
	private TweenGroup _eventHiddenTweenGroup; //Field offset: 0x60
	[SerializeField]
	private TweenGroup _eventTimeOverTweenGroup; //Field offset: 0x68
	[SerializeField]
	private LocalizeStringEvent _eventDescriptionText; //Field offset: 0x70
	[SerializeField]
	private TMP_Text _eventDescriptionTMPText; //Field offset: 0x78
	[SerializeField]
	private TextMeshProUGUI _eventTimerText; //Field offset: 0x80
	[SerializeField]
	private GraphicsPalette _eventIconPalette; //Field offset: 0x88
	[SerializeField]
	private Image _eventIcon; //Field offset: 0x90

	public QuestEventView() { }

	[CompilerGenerated]
	private bool <HideEvent>b__22_0() { }

	public void AddEventDescriptionAdditiveParam(LocalizedString eventDescriptionAdditiveParam) { }

	private void Awake() { }

	private void DeactivateEvent() { }

	[IteratorStateMachine(typeof(<HideEvent>d__22))]
	private IEnumerator HideEvent() { }

	public void HideEventImmediately() { }

	private void OnDestroy() { }

	private void OnEnable() { }

	private void SetActiveEventQuestButton(bool active) { }

	public void SetEventDescription(LocalizedString eventDescription, Sprite icon, PaletteColor iconColor) { }

	public void SetVisibleEvent(bool isShowing) { }

	private void TryUpdateEventDescriptionWithLocalizedParam(string arg0) { }

	public void UpdateTimer(long time) { }

}

