namespace Game.Global.Reputation;

public class ReputationDialogModel : ScreenModel
{
	public LocationTattooUnlockDescription LocationDescription; //Field offset: 0x18
	[CompilerGenerated]
	private string <StartItemId>k__BackingField; //Field offset: 0x20
	public ReputationMode ReputationMode; //Field offset: 0x28
	public int AwardSetDescriptionIndex; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ReputationSceneModel <ReputationSceneModel>k__BackingField; //Field offset: 0x38

	public ReputationSceneModel ReputationSceneModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private string StartItemId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ReputationDialogModel() { }

	[CompilerGenerated]
	public ReputationSceneModel get_ReputationSceneModel() { }

	[CompilerGenerated]
	public string get_StartItemId() { }

	public void Open(string id) { }

	public void Open() { }

	public void Open(LocationTattooUnlockDescription locationDescription, bool isActiveBlackScreen) { }

	[CompilerGenerated]
	private void set_StartItemId(string value) { }

}

