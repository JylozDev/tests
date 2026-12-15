namespace Game.Battle.ClanBattle.Conquest;

public class ClanBattleConquestObjectView : MonoBehaviour
{
	internal enum ConquestObjectState : int
	{
		Disabled = 0,
		Enabled = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ConquestObjectState> <StateElement>k__BackingField; //Field offset: 0x28
	[SerializeField]
	private Vector3 _markerRoot; //Field offset: 0x30

	public Vector3 MarkerRoot
	{
		 get { } //Length: 103
	}

	public private EnumStateElement<ConquestObjectState> StateElement
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ClanBattleConquestObjectView() { }

	public Vector3 get_MarkerRoot() { }

	[CompilerGenerated]
	public EnumStateElement<ConquestObjectState> get_StateElement() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	private void set_StateElement(EnumStateElement<ConquestObjectState> value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

}

