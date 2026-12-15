namespace UnityEngine.UIElements;

[AddComponentMenu("UI Toolkit/World Document Raycaster (UI Toolkit)")]
public class WorldDocumentRaycaster : BaseRaycaster
{
	private static PhysicsDocumentPicker worldPicker; //Field offset: 0x0
	[SerializeField]
	private Camera m_EventCamera; //Field offset: 0x28

	public Camera camera
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public virtual Camera eventCamera
	{
		 get { } //Length: 5
	}

	private static WorldDocumentRaycaster() { }

	public WorldDocumentRaycaster() { }

	public Camera get_camera() { }

	public virtual Camera get_eventCamera() { }

	protected override bool GetWorldRay(PointerEventData eventData, out Ray worldRay, out float maxDistance, out int layerMask) { }

	public virtual void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList) { }

	public void set_camera(Camera value) { }

}

