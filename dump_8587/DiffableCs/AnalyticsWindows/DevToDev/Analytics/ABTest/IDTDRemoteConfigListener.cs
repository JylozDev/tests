namespace DevToDev.Analytics.ABTest;

public interface IDTDRemoteConfigListener
{

	public void OnChanged(Dictionary<String, DTDRemoteConfigSource> updatedKeys) { }

}

