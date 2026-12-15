namespace Game.Global.UI.Carousel;

public class CarouselUpdater : IUpdater
{
	private readonly CarouselModel<T> _model; //Field offset: 0x0
	private readonly CarouselView _view; //Field offset: 0x0
	private readonly CarouselDurations _durations; //Field offset: 0x0
	private readonly IComponentInstantiateContent<PageIndicatorView> _pageIndicatorContent; //Field offset: 0x0
	private readonly List<IDisposableContent`1<PageIndicatorView>> _pageIndicators; //Field offset: 0x0
	private T _shownItem; //Field offset: 0x0
	private float _showTime; //Field offset: 0x0
	private float _switchProgress; //Field offset: 0x0

	public CarouselUpdater`1(CarouselModel<T> model, CarouselView view, CarouselDurations durations, IComponentInstantiateContent<PageIndicatorView> pageIndicatorContent, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__8_0() { }

	private void Show(T item) { }

	private void SyncPageIndicators() { }

	public override void Update() { }

}

