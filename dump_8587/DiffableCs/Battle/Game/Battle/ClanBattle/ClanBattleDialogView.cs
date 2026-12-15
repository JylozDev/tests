namespace Game.Battle.ClanBattle;

public abstract class ClanBattleDialogView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <ButtonLeaveGvG>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private ClanBattleTeamView <MyTeamView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private ClanBattleTeamView <EnemyTeamView>k__BackingField; //Field offset: 0x30

	public abstract ClickButtonView ButtonClose
	{
		 get { } //Length: 0
	}

	public private ClickButtonView ButtonLeaveGvG
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClanBattleTeamView EnemyTeamView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ClanBattleTeamView MyTeamView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected ClanBattleDialogView() { }

	public abstract ClickButtonView get_ButtonClose() { }

	[CompilerGenerated]
	public ClickButtonView get_ButtonLeaveGvG() { }

	[CompilerGenerated]
	public ClanBattleTeamView get_EnemyTeamView() { }

	[CompilerGenerated]
	public ClanBattleTeamView get_MyTeamView() { }

	[CompilerGenerated]
	private void set_ButtonLeaveGvG(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_EnemyTeamView(ClanBattleTeamView value) { }

	[CompilerGenerated]
	private void set_MyTeamView(ClanBattleTeamView value) { }

}

