//Type is in global namespace

public abstract class AkTriggerHandler : MonoBehaviour
{
	public const int AWAKE_TRIGGER_ID = 1151176110; //Field offset: 0x0
	public const int START_TRIGGER_ID = 1281810935; //Field offset: 0x0
	public const int DESTROY_TRIGGER_ID = -358577003; //Field offset: 0x0
	public const int ON_ENABLE_TRIGGER_ID = -320808462; //Field offset: 0x0
	public const int ON_DISABLE_TRIGGER_ID = 716467161; //Field offset: 0x0
	public const int MAX_NB_TRIGGERS = 32; //Field offset: 0x0
	public static Dictionary<UInt32, String> triggerTypes; //Field offset: 0x0
	private bool didDestroy; //Field offset: 0x20
	[Tooltip("List containing the enabled triggers.")]
	public List<Int32> triggerList; //Field offset: 0x28
	public bool useOtherObject; //Field offset: 0x30

	private static AkTriggerHandler() { }

	protected AkTriggerHandler() { }

	protected override void Awake() { }

	public void DoDestroy() { }

	public abstract void HandleEvent(GameObject in_gameObject) { }

	protected override void OnDestroy() { }

	public override void OnEnable() { }

	protected void RegisterTriggers(List<Int32> in_triggerList, Trigger in_delegate) { }

	protected override void Start() { }

	protected void UnregisterTriggers(List<Int32> in_triggerList, Trigger in_delegate) { }

}

