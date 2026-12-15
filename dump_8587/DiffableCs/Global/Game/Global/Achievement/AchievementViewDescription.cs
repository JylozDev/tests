namespace Game.Global.Achievement;

public class AchievementViewDescription : IIdentified
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<AchievementDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private Text <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Text<Int32> <Description>k__BackingField; //Field offset: 0x20

	public private Text<Int32> Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<AchievementDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public AchievementViewDescription() { }

	[CompilerGenerated]
	public Text<Int32> get_Description() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<AchievementDescription> get_Identified() { }

	[CompilerGenerated]
	public Text get_Name() { }

	[CompilerGenerated]
	private void set_Description(Text<Int32> value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<AchievementDescription> value) { }

	[CompilerGenerated]
	private void set_Name(Text value) { }

}

