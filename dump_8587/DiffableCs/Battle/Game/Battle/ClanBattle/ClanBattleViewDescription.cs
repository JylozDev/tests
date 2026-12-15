namespace Game.Battle.ClanBattle;

[CreateAssetMenu(fileName = "ClanBattleViewDescription", menuName = "ScriptableObjects/ViewDescription/ClanBattleViewDescription")]
public class ClanBattleViewDescription : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Секунды до начала битвы, с которых пойдет их отображение в хаде")]
	private float <SecondsToShowCountdown>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private float <FlagBattleZoneHeight>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[SerializeField]
	private TeamGroupViewDescription <Attacker>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private TeamGroupViewDescription <Defender>k__BackingField; //Field offset: 0x28

	public private TeamGroupViewDescription Attacker
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TeamGroupViewDescription Defender
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float FlagBattleZoneHeight
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float SecondsToShowCountdown
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public ClanBattleViewDescription() { }

	[CompilerGenerated]
	public TeamGroupViewDescription get_Attacker() { }

	[CompilerGenerated]
	public TeamGroupViewDescription get_Defender() { }

	[CompilerGenerated]
	public float get_FlagBattleZoneHeight() { }

	[CompilerGenerated]
	public float get_SecondsToShowCountdown() { }

	[CompilerGenerated]
	private void set_Attacker(TeamGroupViewDescription value) { }

	[CompilerGenerated]
	private void set_Defender(TeamGroupViewDescription value) { }

	[CompilerGenerated]
	private void set_FlagBattleZoneHeight(float value) { }

	[CompilerGenerated]
	private void set_SecondsToShowCountdown(float value) { }

}

