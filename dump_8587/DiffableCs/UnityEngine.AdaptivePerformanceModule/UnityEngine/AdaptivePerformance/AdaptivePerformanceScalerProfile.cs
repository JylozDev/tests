namespace UnityEngine.AdaptivePerformance;

public class AdaptivePerformanceScalerProfile : AdaptivePerformanceScalerSettings
{
	[SerializeField]
	private List<AdaptivePerformanceScaler> m_AddedScalers; //Field offset: 0xA0
	[SerializeField]
	[Tooltip("Name of the scaler profile.")]
	private string m_Name; //Field offset: 0xA8

	public List<AdaptivePerformanceScaler> AddedScalers
	{
		 get { } //Length: 10
	}

	public string Name
	{
		 get { } //Length: 10
		 set { } //Length: 19
	}

	public AdaptivePerformanceScalerProfile() { }

	internal void EnableAddedScalers() { }

	public List<AdaptivePerformanceScaler> get_AddedScalers() { }

	public string get_Name() { }

	internal void RemoveAllAddedScalersFromIndexer() { }

	public void set_Name(string value) { }

}

