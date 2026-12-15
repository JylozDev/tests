//Type is in global namespace

public class AkGameObjEnvironmentData
{
	private readonly List<AkEnvironment> activeEnvironments; //Field offset: 0x10
	private readonly List<AkEnvironment> activeEnvironmentsFromPortals; //Field offset: 0x18
	private readonly List<AkEnvironmentPortal> activePortals; //Field offset: 0x20
	private readonly AkAuxSendArray auxSendValues; //Field offset: 0x28
	private Vector3 lastPosition; //Field offset: 0x30
	private bool hasEnvironmentListChanged; //Field offset: 0x3C
	private bool hasActivePortalListChanged; //Field offset: 0x3D
	private bool hasSentZero; //Field offset: 0x3E

	public AkGameObjEnvironmentData() { }

	public void AddAkEnvironment(Collider environmentCollider, Collider gameObjectCollider) { }

	private void AddHighestPriorityEnvironments(Vector3 position) { }

	private void AddHighestPriorityEnvironmentsFromPortals(Vector3 position) { }

	private bool AkEnvironmentBelongsToActivePortals(AkEnvironment env) { }

	public void RemoveAkEnvironment(Collider environmentCollider, Collider gameObjectCollider) { }

	private void RemoveEnvironment(AkEnvironment env) { }

	private void TryAddEnvironment(AkEnvironment env) { }

	public void UpdateAuxSend(GameObject gameObject, Vector3 position) { }

}

