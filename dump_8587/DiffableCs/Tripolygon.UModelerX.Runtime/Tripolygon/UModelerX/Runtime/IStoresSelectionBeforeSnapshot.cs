namespace Tripolygon.UModelerX.Runtime;

public interface IStoresSelectionBeforeSnapshot
{

	public bool HasSelectionBeforeSnapshot
	{
		 get { } //Length: 0
	}

	public bool get_HasSelectionBeforeSnapshot() { }

	public void RestoreBeforeToLayer(TexturePaintData data) { }

}

