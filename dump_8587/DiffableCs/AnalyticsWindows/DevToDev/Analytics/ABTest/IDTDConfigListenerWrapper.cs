namespace DevToDev.Analytics.ABTest;

internal interface IDTDConfigListenerWrapper
{

	public IDTDRemoteConfigListener ConfigListener
	{
		 set { } //Length: 0
	}

	public void set_ConfigListener(IDTDRemoteConfigListener value) { }

}

