using System;

namespace VisionCore
{
    /// <summary>
    /// Represents a tetrachromatic visual system with 4 receptor channels (UVS, SWS, MWS, LWS) and their 
    /// respective spectral sensitivities and receptor noise.
    /// 4 curves of receptor sensitivities (UVS, SWS, MWS, LWS) and 4 values of receptor noise (UVS, SWS, MWS, LWS)
    /// </summary>
    public sealed class TetraChromSystem
    {
        public SpectralCurve UVSSensivity {get;}
        public SpectralCurve SWSSensivity {get;}
        public SpectralCurve MWSSensivity {get;}
        public SpectralCurve LWSSensivity {get;}
        
        /// <summary>
        /// Noise for receptor channels. e = (e_UVS, e_SWS, e_MWS, e_LWS)
        /// In Vorobyev - Osorio e_i = weberFraction / sqrt(relativeConeCount_i)
        /// </summary>
        public TetraChromResponse ReceptorNoise;

        public TetraChromSystem(SpectralCurve uvs, SpectralCurve sws, SpectralCurve mws, SpectralCurve lws, TetraChromResponse receptorNoise)
        {
            SpectralCurve.EnsureCompatibility(uvs, sws);
            SpectralCurve.EnsureCompatibility(uvs, mws);
            SpectralCurve.EnsureCompatibility(uvs, lws);
            
            if(receptorNoise.UVS <= 0.0 || receptorNoise.SWS <= 0.0 || receptorNoise.MWS <= 0.0 || receptorNoise.LWS <= 0.0)
                throw new ArgumentOutOfRangeException(nameof(receptorNoise), "Receptor noise has to be non-negative");
            UVSSensivity = uvs;
            SWSSensivity = sws;
            MWSSensivity = mws;
            LWSSensivity = lws;
            ReceptorNoise = receptorNoise;
        }
    }
}
