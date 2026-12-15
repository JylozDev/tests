namespace Tripolygon.UModelerX.Runtime;

public interface IToolSetOwner
{

	public bool IsSuspended
	{
		 get { } //Length: 0
	}

	public bool get_IsSuspended() { }

	public IEditorObject GetEditorObject() { }

	public IEditorObject[] GetEditorObjects() { }

}

