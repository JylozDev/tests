namespace Game.Global.SkinCenter.Context;

public interface ISkinCenterHoverContext
{

	public bool IsBeganHover
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool get_IsBeganHover() { }

	public void OnBeginHover() { }

	public void set_IsBeganHover(bool value) { }

}

