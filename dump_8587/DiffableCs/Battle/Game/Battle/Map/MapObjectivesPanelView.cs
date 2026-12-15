namespace Game.Battle.Map;

public class MapObjectivesPanelView : MonoBehaviour
{
	internal enum ObjectivesPanelVisibility : int
	{
		Collapsed = 0,
		Shown = 1,
	}

	[CompilerGenerated]
	[EnumInfo(typeof(ObjectivesPanelVisibility))]
	[SerializeField]
	private EnumStateElement<ObjectivesPanelVisibility> <PanelState>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private List<MapCollectionPanelView> <CollectionPanels>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private QuestTutorialView <QuestTutorial>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private MapEventPanelView <EventPanel>k__BackingField; //Field offset: 0x38

	public private List<MapCollectionPanelView> CollectionPanels
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MapEventPanelView EventPanel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<ObjectivesPanelVisibility> PanelState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private QuestTutorialView QuestTutorial
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MapObjectivesPanelView() { }

	[CompilerGenerated]
	public List<MapCollectionPanelView> get_CollectionPanels() { }

	[CompilerGenerated]
	public MapEventPanelView get_EventPanel() { }

	[CompilerGenerated]
	public EnumStateElement<ObjectivesPanelVisibility> get_PanelState() { }

	[CompilerGenerated]
	public QuestTutorialView get_QuestTutorial() { }

	[CompilerGenerated]
	private void set_CollectionPanels(List<MapCollectionPanelView> value) { }

	[CompilerGenerated]
	private void set_EventPanel(MapEventPanelView value) { }

	[CompilerGenerated]
	private void set_PanelState(EnumStateElement<ObjectivesPanelVisibility> value) { }

	[CompilerGenerated]
	private void set_QuestTutorial(QuestTutorialView value) { }

}

