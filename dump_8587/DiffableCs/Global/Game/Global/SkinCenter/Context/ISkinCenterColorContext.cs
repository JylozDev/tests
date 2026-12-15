namespace Game.Global.SkinCenter.Context;

public interface ISkinCenterColorContext : ISkinCenterSelectableContext
{

	public Color Color
	{
		 get { } //Length: 0
	}

	public bool Confirmed
	{
		 get { } //Length: 0
	}

	public bool Selected
	{
		 get { } //Length: 0
	}

	public Color get_Color() { }

	public bool get_Confirmed() { }

	public bool get_Selected() { }

}

