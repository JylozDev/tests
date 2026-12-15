namespace Game.Rendering.OutZones;

[RequireComponent(typeof(MaterialInstanceProvider))]
public class OutZonesStencilView : MonoBehaviour
{
	private static readonly int _stencilEnableID; //Field offset: 0x0
	private static readonly List<Material> _materialInstances; //Field offset: 0x8
	[SerializeField]
	private MaterialInstanceProvider _materialInstanceProvider; //Field offset: 0x20

	private static OutZonesStencilView() { }

	public OutZonesStencilView() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Reset() { }

	public void UpdateStencil(bool isEnable) { }

}

