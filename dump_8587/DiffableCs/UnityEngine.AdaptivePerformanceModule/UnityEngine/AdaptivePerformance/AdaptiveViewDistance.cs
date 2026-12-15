namespace UnityEngine.AdaptivePerformance;

public class AdaptiveViewDistance : AdaptivePerformanceScaler
{
	private float m_DefaultFarClipPlane; //Field offset: 0x40

	public AdaptiveViewDistance() { }

	protected virtual void Awake() { }

	protected virtual void OnDisabled() { }

	protected virtual void OnEnabled() { }

	protected virtual void OnLevel() { }

}

