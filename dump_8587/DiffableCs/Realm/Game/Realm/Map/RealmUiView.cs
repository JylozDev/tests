namespace Game.Realm.Map;

public class RealmUiView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private RealmZoomView <ZoomView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CameraClickInputView <CameraClickInput>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CameraDragInputView <CameraDragInput>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <LocationMarkersContainer>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <AdditionalMarkersContainer>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private ClanShowdownIconUiView <ClanShowdownIconUiView>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private IconNotificationView <TaxIconNotificationView>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private RealmHudActiveView <HudActiveView>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private RealmMapCanvas <ZoomInCanvas>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private RealmSectorNameUiView <SectorName>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private ChatHudView <ChatHudView>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private QuestTutorialView <QuestView>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private RealmInfoView <RealmInfoView>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private GameObject <PlotAlarmView>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[Header("Локации")]
	[SerializeField]
	private ButtonView <HomeLocation>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private ButtonView <TradeLocation>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private ButtonView <HubLocation>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private ButtonView <CityLocation>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private HighlightAnimationView <LocationHighlighter>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private StateGroup <HasHomeState>k__BackingField; //Field offset: 0xB8

	public private RectTransform AdditionalMarkersContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CameraClickInputView CameraClickInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CameraDragInputView CameraDragInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ChatHudView ChatHudView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ButtonView CityLocation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ClanShowdownIconUiView ClanShowdownIconUiView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private StateGroup HasHomeState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ButtonView HomeLocation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private ButtonView HubLocation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RealmHudActiveView HudActiveView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private HighlightAnimationView LocationHighlighter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RectTransform LocationMarkersContainer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject PlotAlarmView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private QuestTutorialView QuestView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RealmInfoView RealmInfoView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private RealmSectorNameUiView SectorName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private IconNotificationView TaxIconNotificationView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ButtonView TradeLocation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RealmMapCanvas ZoomInCanvas
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private RealmZoomView ZoomView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RealmUiView() { }

	[CompilerGenerated]
	public RectTransform get_AdditionalMarkersContainer() { }

	[CompilerGenerated]
	public CameraClickInputView get_CameraClickInput() { }

	[CompilerGenerated]
	public CameraDragInputView get_CameraDragInput() { }

	[CompilerGenerated]
	public ChatHudView get_ChatHudView() { }

	[CompilerGenerated]
	public ButtonView get_CityLocation() { }

	[CompilerGenerated]
	public ClanShowdownIconUiView get_ClanShowdownIconUiView() { }

	[CompilerGenerated]
	public StateGroup get_HasHomeState() { }

	[CompilerGenerated]
	public ButtonView get_HomeLocation() { }

	[CompilerGenerated]
	public ButtonView get_HubLocation() { }

	[CompilerGenerated]
	public RealmHudActiveView get_HudActiveView() { }

	[CompilerGenerated]
	public HighlightAnimationView get_LocationHighlighter() { }

	[CompilerGenerated]
	public RectTransform get_LocationMarkersContainer() { }

	[CompilerGenerated]
	public GameObject get_PlotAlarmView() { }

	[CompilerGenerated]
	public QuestTutorialView get_QuestView() { }

	[CompilerGenerated]
	public RealmInfoView get_RealmInfoView() { }

	[CompilerGenerated]
	public RealmSectorNameUiView get_SectorName() { }

	[CompilerGenerated]
	public IconNotificationView get_TaxIconNotificationView() { }

	[CompilerGenerated]
	public ButtonView get_TradeLocation() { }

	[CompilerGenerated]
	public RealmMapCanvas get_ZoomInCanvas() { }

	[CompilerGenerated]
	public RealmZoomView get_ZoomView() { }

	[CompilerGenerated]
	private void set_AdditionalMarkersContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_CameraClickInput(CameraClickInputView value) { }

	[CompilerGenerated]
	private void set_CameraDragInput(CameraDragInputView value) { }

	[CompilerGenerated]
	private void set_ChatHudView(ChatHudView value) { }

	[CompilerGenerated]
	private void set_CityLocation(ButtonView value) { }

	[CompilerGenerated]
	private void set_ClanShowdownIconUiView(ClanShowdownIconUiView value) { }

	[CompilerGenerated]
	private void set_HasHomeState(StateGroup value) { }

	[CompilerGenerated]
	private void set_HomeLocation(ButtonView value) { }

	[CompilerGenerated]
	private void set_HubLocation(ButtonView value) { }

	[CompilerGenerated]
	private void set_HudActiveView(RealmHudActiveView value) { }

	[CompilerGenerated]
	private void set_LocationHighlighter(HighlightAnimationView value) { }

	[CompilerGenerated]
	private void set_LocationMarkersContainer(RectTransform value) { }

	[CompilerGenerated]
	private void set_PlotAlarmView(GameObject value) { }

	[CompilerGenerated]
	private void set_QuestView(QuestTutorialView value) { }

	[CompilerGenerated]
	private void set_RealmInfoView(RealmInfoView value) { }

	[CompilerGenerated]
	private void set_SectorName(RealmSectorNameUiView value) { }

	[CompilerGenerated]
	private void set_TaxIconNotificationView(IconNotificationView value) { }

	[CompilerGenerated]
	private void set_TradeLocation(ButtonView value) { }

	[CompilerGenerated]
	private void set_ZoomInCanvas(RealmMapCanvas value) { }

	[CompilerGenerated]
	private void set_ZoomView(RealmZoomView value) { }

}

