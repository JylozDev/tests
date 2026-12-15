namespace Game.Battle.Entities.Player.BattleAssistance.Debug;

public class BattleAssistanceDebugView : MonoBehaviour
{
	[Header("Targeting")]
	[SerializeField]
	private bool _isTargetingEnabled; //Field offset: 0x20
	[SerializeField]
	private bool _drawMainPointRaycasts; //Field offset: 0x21
	[SerializeField]
	private bool _drawAdditionalPointRaycasts; //Field offset: 0x22
	[SerializeField]
	[Space]
	private bool _drawRegularGrid; //Field offset: 0x23
	[Header("Aim Assist")]
	[SerializeField]
	private bool _isAimAssistEnabled; //Field offset: 0x24
	[SerializeField]
	private bool _drawDirectionCorrection; //Field offset: 0x25
	[Header("Auto Fire")]
	[SerializeField]
	private bool _isAutoFireEnabled; //Field offset: 0x26

	public BattleAssistanceDebugView() { }

}

