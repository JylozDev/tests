//Type is in global namespace

public abstract class AkDragDropTriggerHandler : AkTriggerHandler
{

	protected abstract BaseType WwiseType
	{
		 get { } //Length: 0
	}

	protected AkDragDropTriggerHandler() { }

	protected virtual void Awake() { }

	protected abstract BaseType get_WwiseType() { }

	protected virtual void OnDestroy() { }

	protected virtual void Start() { }

}

