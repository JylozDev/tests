//Type is in global namespace

[AddComponentMenu("Wwise/Spatial Audio/AkRadialEmitter")]
[DisallowMultipleComponent]
[RequireComponent(typeof(AkGameObj))]
public class AkRadialEmitter : MonoBehaviour
{
	[Tooltip("Define the outer radius around each sound position to simulate a radial sound source. If the listener is outside the outer radius, the spread is defined by the area that the sphere takes in the listener field of view. When the listener intersects the outer radius, the spread is exactly 50%. When the listener is in between the inner and outer radius, the spread interpolates linearly from 50% to 100%.")]
	public float outerRadius; //Field offset: 0x20
	[Tooltip("Define an inner radius around each sound position to simulate a radial sound source. If the listener is inside the inner radius, the spread is 100%.")]
	public float innerRadius; //Field offset: 0x24
	private float previousOuterRadius; //Field offset: 0x28
	private float previousInnerRadius; //Field offset: 0x2C

	public AkRadialEmitter() { }

	private void OnEnable() { }

	public void SetGameObjectInnerRadius(float in_innerRadius) { }

	public void SetGameObjectOuterRadius(float in_outerRadius) { }

	public void SetGameObjectRadius(float in_outerRadius, float in_innerRadius) { }

	public void SetGameObjectRadius() { }

	public void SetGameObjectRadius(GameObject in_gameObject) { }

}

