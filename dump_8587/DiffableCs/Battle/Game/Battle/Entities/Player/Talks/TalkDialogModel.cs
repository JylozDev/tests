namespace Game.Battle.Entities.Player.Talks;

public class TalkDialogModel : ScreenModel
{
	[CompilerGenerated]
	private TalkGraph <Graph>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private LocalizedString <Target>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <EntityId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private TalkDialogSceneView <TalkDialogSceneView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <IsHidden>k__BackingField; //Field offset: 0x38
	public readonly HashSet<TutorialStepDescription> TutorialStepsToComplete; //Field offset: 0x40

	public private int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TalkGraph Graph
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool IsHidden
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private TalkDialogSceneView TalkDialogSceneView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Target
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TalkDialogModel() { }

	public void Close() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public TalkGraph get_Graph() { }

	[CompilerGenerated]
	public bool get_IsHidden() { }

	[CompilerGenerated]
	public TalkDialogSceneView get_TalkDialogSceneView() { }

	[CompilerGenerated]
	public LocalizedString get_Target() { }

	public void Open(TalkGraph graph, LocalizedString targetName, int entityId, TalkDialogSceneView talkDialogSceneView) { }

	[CompilerGenerated]
	private void set_EntityId(int value) { }

	[CompilerGenerated]
	private void set_Graph(TalkGraph value) { }

	[CompilerGenerated]
	private void set_IsHidden(bool value) { }

	[CompilerGenerated]
	private void set_TalkDialogSceneView(TalkDialogSceneView value) { }

	[CompilerGenerated]
	private void set_Target(LocalizedString value) { }

	public void SetHiddenState(bool isHidden) { }

}

