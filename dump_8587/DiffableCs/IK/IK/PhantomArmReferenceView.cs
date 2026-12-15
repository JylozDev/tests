namespace IK;

public sealed class PhantomArmReferenceView : ManualBehaviour
{
	[SerializeField]
	private Transform _source; //Field offset: 0x20
	[SerializeField]
	private Transform _reference; //Field offset: 0x28

	public PhantomArmReferenceView() { }

	public virtual void ManualUpdate() { }

}

