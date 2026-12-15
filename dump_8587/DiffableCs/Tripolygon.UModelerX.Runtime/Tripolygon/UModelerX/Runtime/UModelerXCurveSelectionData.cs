namespace Tripolygon.UModelerX.Runtime;

public class UModelerXCurveSelectionData
{
	internal sealed class SelectionChangedEventHandler : MulticastDelegate
	{

		public SelectionChangedEventHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		public override void Invoke() { }

	}

	[CompilerGenerated]
	private SelectionChangedEventHandler SelectionChanged; //Field offset: 0x10
	private Int32[] selectPoints; //Field offset: 0x18

	public event SelectionChangedEventHandler SelectionChanged
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public Int32[] SelectPoints
	{
		 get { } //Length: 5
		 set { } //Length: 57
	}

	public UModelerXCurveSelectionData() { }

	[CompilerGenerated]
	public void add_SelectionChanged(SelectionChangedEventHandler value) { }

	public Int32[] get_SelectPoints() { }

	public void OnSelectedChanged() { }

	[CompilerGenerated]
	public void remove_SelectionChanged(SelectionChangedEventHandler value) { }

	public void set_SelectPoints(Int32[] value) { }

}

