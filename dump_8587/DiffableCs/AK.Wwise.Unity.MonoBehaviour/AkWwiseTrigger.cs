//Type is in global namespace

[AddComponentMenu("Wwise/AkWwiseTrigger")]
[ExecuteInEditMode]
public class AkWwiseTrigger : AkDragDropTriggerHandler
{
	public Trigger data; //Field offset: 0x38

	protected virtual BaseType WwiseType
	{
		 get { } //Length: 5
	}

	public AkWwiseTrigger() { }

	protected virtual void Awake() { }

	protected virtual BaseType get_WwiseType() { }

	public virtual void HandleEvent(GameObject in_gameObject) { }

	protected virtual void Start() { }

}

