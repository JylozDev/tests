namespace DevToDev.Analytics.UnityWrapper.Windows;

public interface IDTDRemoteConfigListener
{

	public void OnChanged(DTDRemoteConfigUpdate update) { }

	public void OnDeleteExperimentConfig() { }

}

