namespace Game.Battle.Markers;

public class MarkerFadeByTimerViewDescription : ScriptableObject
{
	[SerializeField]
	public long FadeDelay; //Field offset: 0x18
	[Range(0, 1)]
	[SerializeField]
	private float _fadeMinAlpha; //Field offset: 0x20

	public MarkerFadeByTimerViewDescription() { }

	public float GetAlpha(long fadeDelay, long duration, long endTs, long time) { }

}

