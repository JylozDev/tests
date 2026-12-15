namespace Game.Global.Tutorial;

public class TutorialStepViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<TutorialStepDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	public LocalizedString QuestHint; //Field offset: 0x18
	[SerializeField]
	public Text[] SubQuestHints; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private LocalizedString <RealmQuestHint>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private bool <RealmMarkerHighlight>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private int <SubStepsCount>k__BackingField; //Field offset: 0x34

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<TutorialStepDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool RealmMarkerHighlight
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private LocalizedString RealmQuestHint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int SubStepsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public TutorialStepViewDescription() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<TutorialStepDescription> get_Identified() { }

	[CompilerGenerated]
	public bool get_RealmMarkerHighlight() { }

	[CompilerGenerated]
	public LocalizedString get_RealmQuestHint() { }

	[CompilerGenerated]
	public int get_SubStepsCount() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<TutorialStepDescription> value) { }

	[CompilerGenerated]
	private void set_RealmMarkerHighlight(bool value) { }

	[CompilerGenerated]
	private void set_RealmQuestHint(LocalizedString value) { }

	[CompilerGenerated]
	private void set_SubStepsCount(int value) { }

}

