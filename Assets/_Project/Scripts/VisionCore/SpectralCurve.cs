using System;

namespace VisionCore
{
    /// <summary>
    /// Spectral curve is a representation of a function that maps wavelength to some value (reflectance, transmittance, sensitivity)
    /// (e.g. 300-700nm with 5nm step, 81 values)
    /// </summary>
    public sealed class SpectralCurve
    {
        public double StartWaveLengthNm {get;}
        public double StepNm {get;}
        public double[] Values {get;}

        public int Length => Values.Length;
        public double EndWaveLengthNm => StartWaveLengthNm + StepNm * Math.Max(0, Values.Length-1);

        //Constructor
        public SpectralCurve(double[] _values, double _startWave = 300.0, double _step = 5.0)
        {
            if(_values == null || _values.Length < 2)
                throw new ArgumentException("Spectrum has to obtain more than 2 values");
            if(_step <= 0.0)
                throw new ArgumentOutOfRangeException(nameof(_step), "Wavelength step has to be positive");
            Values = (double[])_values.Clone();
            StartWaveLengthNm = _startWave;
            StepNm = _step;
        }

        public static void EnsureCompatibility(SpectralCurve one, SpectralCurve two)
        {
            if(one == null || two == null)
                throw new ArgumentNullException(one == null ? nameof(one) : nameof(two));
            if(Math.Abs(one.StartWaveLengthNm - two.StartWaveLengthNm) > 1e-6 || Math.Abs(one.StepNm - two.StepNm) > 1e-6 || one.Length != two.Length)
                throw new ArgumentException("Spectral curves are not compatible");
        }        
    }
}
