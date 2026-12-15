namespace Utils.RealtimeLights;

public interface IRealtimeLightsController
{

	public void Register(RealtimeLight realtimeLight) { }

	public void UnRegister(RealtimeLight realtimeLight) { }

	public void UpdateDefaultIntensity(RealtimeLight realtimeLight) { }

}

