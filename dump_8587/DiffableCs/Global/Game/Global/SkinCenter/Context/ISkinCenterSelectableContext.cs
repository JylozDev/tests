namespace Game.Global.SkinCenter.Context;

public interface ISkinCenterSelectableContext
{

	public bool IsClicked
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool get_IsClicked() { }

	public void OnSelect() { }

	public void set_IsClicked(bool value) { }

}

