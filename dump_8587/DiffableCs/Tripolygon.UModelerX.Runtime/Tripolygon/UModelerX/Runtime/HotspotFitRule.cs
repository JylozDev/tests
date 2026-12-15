namespace Tripolygon.UModelerX.Runtime;

public class HotspotFitRule : HotspotRule
{
	internal enum FitType : int
	{
		Fit = 0,
		Anchor = 1,
	}

	[SerializeField]
	public FitType Type; //Field offset: 0x20
	[SerializeField]
	public bool LeftBottom; //Field offset: 0x24
	[SerializeField]
	public bool RightBottom; //Field offset: 0x25
	[SerializeField]
	public bool RightTop; //Field offset: 0x26
	[SerializeField]
	public bool LeftTop; //Field offset: 0x27

	public HotspotFitRule() { }

	public virtual HotspotRule Clone() { }

	public virtual void Copy(HotspotRule source) { }

}

