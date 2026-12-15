namespace Utils.Builder.Content.Water.Scripts.FFT;

[IsReadOnly]
public struct FFTConfiguration : IEquatable<FFTConfiguration>
{
	private readonly WaterFFTModuleSettings _settings; //Field offset: 0x0
	private readonly ComputeShader _initialSpectrum; //Field offset: 0x8
	private readonly ComputeShader _timeDependentSpectrum; //Field offset: 0x10
	private readonly ComputeShader _fft; //Field offset: 0x18
	private readonly int _resolution; //Field offset: 0x20
	private readonly int _cascadesNumber; //Field offset: 0x24

	public bool HasRequiredShaders
	{
		 get { } //Length: 186
	}

	public FFTConfiguration(WaterFFTModuleSettings settings) { }

	public override bool Equals(FFTConfiguration other) { }

	public virtual bool Equals(object obj) { }

	public bool get_HasRequiredShaders() { }

	public virtual int GetHashCode() { }

}

