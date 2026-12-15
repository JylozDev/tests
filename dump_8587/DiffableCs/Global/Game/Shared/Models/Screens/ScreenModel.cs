namespace Game.Shared.Models.Screens;

public class ScreenModel : IScreenModel
{
	[CompilerGenerated]
	private ScreenState <ScreenState>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private IntentionScreen <Intention>k__BackingField; //Field offset: 0x14

	public override IntentionScreen Intention
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override bool IsVisible
	{
		 get { } //Length: 17
	}

	public override ScreenState ScreenState
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ScreenModel() { }

	[CompilerGenerated]
	public override IntentionScreen get_Intention() { }

	public override bool get_IsVisible() { }

	[CompilerGenerated]
	public override ScreenState get_ScreenState() { }

	[CompilerGenerated]
	public override void set_Intention(IntentionScreen value) { }

	[CompilerGenerated]
	public override void set_ScreenState(ScreenState value) { }

}

