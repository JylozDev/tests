namespace Game.Battle.TrafficLights;

public class TrafficLightSignalParameters
{
	[SerializeField]
	private TrafficLightShaderParameters _permitMove; //Field offset: 0x10
	[SerializeField]
	private TrafficLightShaderParameters _warning; //Field offset: 0x18
	[SerializeField]
	private TrafficLightShaderParameters _forbidding; //Field offset: 0x20

	public TrafficLightSignalParameters() { }

	public TrafficLightShaderParameters TrafficLightShaderParameters(TrafficLightSignalType trafficLightSignalType) { }

}

