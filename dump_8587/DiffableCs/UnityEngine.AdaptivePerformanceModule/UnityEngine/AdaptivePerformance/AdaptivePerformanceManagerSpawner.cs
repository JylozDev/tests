namespace UnityEngine.AdaptivePerformance;

internal class AdaptivePerformanceManagerSpawner : ScriptableObject
{
	public const string AdaptivePerformanceManagerObjectName = "AdaptivePerformanceManager"; //Field offset: 0x0
	private GameObject m_ManagerGameObject; //Field offset: 0x18

	public GameObject ManagerGameObject
	{
		 get { } //Length: 7
	}

	public AdaptivePerformanceManagerSpawner() { }

	public void Deinitialize() { }

	public GameObject get_ManagerGameObject() { }

	public void Initialize(bool isCheckingProvider) { }

	private void InstallScalers(AdaptivePerformanceScalerProfile profile, IAdaptivePerformanceSettings settings) { }

	private void OnEnable() { }

}

