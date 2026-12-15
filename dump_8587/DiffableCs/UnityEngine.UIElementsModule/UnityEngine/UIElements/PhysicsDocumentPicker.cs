namespace UnityEngine.UIElements;

internal class PhysicsDocumentPicker
{

	public PhysicsDocumentPicker() { }

	private bool GetCapturingDocument(int pointerId, out UIDocument capturingDocument) { }

	private void Pick(Ray worldRay, float maxDistance, int layerMask, out Collider collider, out UIDocument document, out VisualElement pickedElement, out float distance) { }

	public bool TryPickWithCapture(int pointerId, Ray worldRay, float maxDistance, int layerMask, out Collider collider, out UIDocument document, out VisualElement elementUnderPointer, out float distance, out bool captured) { }

}

