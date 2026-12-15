namespace Game.Global.Prison;

[CreateAssetMenu(fileName = "PrisonLocalization", menuName = "ScriptableObjects/PrisonLocalization")]
public class PrisonLocalization : ScriptableObject
{
	[CompilerGenerated]
	[Header("Surrender Dialog")]
	[SerializeField]
	private Text <SurrenderToFedsDialogTitle>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Text <SurrenderToFedsDialogDescription>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Text <SurrenderToFedsDialogLostMailRewardsWarning>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Header("Rename")]
	[SerializeField]
	private Text <RenameTargetAction>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Text <RenameDialogTitle>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Text <RenameSucceededNotification>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private Text <RenameFailedNotification>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[Header("Accusation Dialog")]
	[SerializeField]
	private ReadOnly<Int32> <AccusationTotalTermLimitHint>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private ReadOnly<Int32> <AccusationRealmTermLimitHint>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private ReadOnly<Int32> <AccusationDailyTermLimitHint>k__BackingField; //Field offset: 0x60

	public private ReadOnly<Int32> AccusationDailyTermLimitHint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 15
	}

	public private ReadOnly<Int32> AccusationRealmTermLimitHint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 15
	}

	public private ReadOnly<Int32> AccusationTotalTermLimitHint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 15
	}

	public private Text RenameDialogTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text RenameFailedNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text RenameSucceededNotification
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text RenameTargetAction
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text SurrenderToFedsDialogDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text SurrenderToFedsDialogLostMailRewardsWarning
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text SurrenderToFedsDialogTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PrisonLocalization() { }

	[CompilerGenerated]
	public ReadOnly<Int32> get_AccusationDailyTermLimitHint() { }

	[CompilerGenerated]
	public ReadOnly<Int32> get_AccusationRealmTermLimitHint() { }

	[CompilerGenerated]
	public ReadOnly<Int32> get_AccusationTotalTermLimitHint() { }

	[CompilerGenerated]
	public Text get_RenameDialogTitle() { }

	[CompilerGenerated]
	public Text get_RenameFailedNotification() { }

	[CompilerGenerated]
	public Text get_RenameSucceededNotification() { }

	[CompilerGenerated]
	public Text get_RenameTargetAction() { }

	[CompilerGenerated]
	public Text get_SurrenderToFedsDialogDescription() { }

	[CompilerGenerated]
	public Text get_SurrenderToFedsDialogLostMailRewardsWarning() { }

	[CompilerGenerated]
	public Text get_SurrenderToFedsDialogTitle() { }

	[CompilerGenerated]
	private void set_AccusationDailyTermLimitHint(ReadOnly<Int32> value) { }

	[CompilerGenerated]
	private void set_AccusationRealmTermLimitHint(ReadOnly<Int32> value) { }

	[CompilerGenerated]
	private void set_AccusationTotalTermLimitHint(ReadOnly<Int32> value) { }

	[CompilerGenerated]
	private void set_RenameDialogTitle(Text value) { }

	[CompilerGenerated]
	private void set_RenameFailedNotification(Text value) { }

	[CompilerGenerated]
	private void set_RenameSucceededNotification(Text value) { }

	[CompilerGenerated]
	private void set_RenameTargetAction(Text value) { }

	[CompilerGenerated]
	private void set_SurrenderToFedsDialogDescription(Text value) { }

	[CompilerGenerated]
	private void set_SurrenderToFedsDialogLostMailRewardsWarning(Text value) { }

	[CompilerGenerated]
	private void set_SurrenderToFedsDialogTitle(Text value) { }

}

