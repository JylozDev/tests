//Type is in global namespace

public class AkTriggerCollisionEnter : AkTriggerBase
{
	public GameObject triggerObject; //Field offset: 0x28

	public AkTriggerCollisionEnter() { }

	private void OnCollisionEnter(Collision in_other) { }

	private void OnTriggerEnter(Collider in_other) { }

}

