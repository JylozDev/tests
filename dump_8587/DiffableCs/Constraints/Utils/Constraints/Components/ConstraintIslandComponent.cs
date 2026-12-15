namespace Utils.Constraints.Components;

public class ConstraintIslandComponent : MonoBehaviour, ISerializationCallbackReceiver
{
	[HideInInspector]
	[SerializeField]
	public Transform Parent; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	public List<ConstraintComponent> Constraints; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	public List<ConstraintHierarchyNodeComponentData> HierarchyNodes; //Field offset: 0x30

	public ConstraintIslandComponent() { }

	public void SaveCurrentStateToCache() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

