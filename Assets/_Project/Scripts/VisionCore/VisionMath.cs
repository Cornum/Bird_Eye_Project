using System;

namespace VisionCore
{
    public sealed class VisionMath
    {

        /// <summary>
        /// Calculates the quantum catch of a tetrachromatic visual system given the reflectance spectrum,
        /// illumination spectrum, and the visual system's spectral sensitivities.
        /// AC_j = ∫ R(λ) * I(λ) * S_j(λ) dλ
        /// </summary>
        public static TetraChromResponse CalculateQuantumCatch(
        SpectralCurve _reflectance,
        SpectralCurve _illumination,    
        TetraChromSystem _visualSystem,
        EnumCalculationMethod _method = EnumCalculationMethod.Rectangle
        )
        {
            SpectralCurve.EnsureCompatibility(_reflectance, _illumination);
            SpectralCurve.EnsureCompatibility(_reflectance, _visualSystem.UVSSensivity);

            int n = _reflectance.Length;
            double dLambda = _reflectance.StepNm;

            var refl = _reflectance.Values;
            var illum = _illumination.Values;
            var uvs = _visualSystem.UVSSensivity.Values;
            var sws = _visualSystem.SWSSensivity.Values;
            var mws = _visualSystem.MWSSensivity.Values;
            var lws = _visualSystem.LWSSensivity.Values;

            double sumUVS = 0.0, sumSWS = 0.0, sumMWS = 0.0, sumLWS = 0.0;
            
            // Rectangular method
            if(_method == EnumCalculationMethod.Rectangle)
            {
                for(int k = 0; k < n; k++)
                {
                    double f = refl[k] * illum[k];
                    sumUVS += f * uvs[k];
                    sumSWS += f * sws[k];
                    sumMWS += f * mws[k];
                    sumLWS += f * lws[k];
                }
                return new TetraChromResponse(sumUVS * dLambda, sumSWS * dLambda, sumMWS * dLambda, sumLWS * dLambda);
            }
            // Trapezoidal method
            for(int k = 0; k < n; k++)
            {
                double weight = (k == 0 || k == n-1) ? 0.5 : 1.0;
                double f = refl[k] * illum[k];
                sumUVS += f * uvs[k] * weight;
                sumSWS += f * sws[k] * weight;
                sumMWS += f * mws[k] * weight;
                sumLWS += f * lws[k] * weight;
            }
            return new TetraChromResponse(sumUVS * dLambda, sumSWS * dLambda, sumMWS * dLambda, sumLWS * dLambda);
        }
        
        /// <summary>
        /// Quantum catch normalization by background quantum catch.
        /// </summary>
        public static TetraChromResponse AdaptToBackground(TetraChromResponse quantumCatch, TetraChromResponse backgroundQuantumCatch)
        {
            ThrowIfNotPositive(backgroundQuantumCatch, nameof(backgroundQuantumCatch));
            return quantumCatch / backgroundQuantumCatch;
        }

        /// <summary>
        /// Chromatic distance calculation in a tetrachromatic system using the Vorobyev-Osorio model.
        /// DeltaS = sqrt( (Δf_UVS / e_UVS)^2 + (Δf_SWS / e_SWS)^2 + (Δf_MWS / e_MWS)^2 + (Δf_LWS / e_LWS)^2 )
        /// [DeltaS] = Just Noticeable Difference (JND)
        /// </summary>
        public static double CalculateChromaticDistanceJND(TetraChromResponse adaptedStimulusOne, TetraChromResponse adaptedStimulusTwo, TetraChromResponse receptorNoise)
        {
            ThrowIfNotPositive(adaptedStimulusOne, nameof(adaptedStimulusOne));
            ThrowIfNotPositive(adaptedStimulusTwo, nameof(adaptedStimulusTwo));
            ThrowIfNotPositive(receptorNoise, nameof(receptorNoise));
        

            //df_i = ln(q_i1 / q_i2)
            double dfUVS = Math.Log(adaptedStimulusOne.UVS / adaptedStimulusTwo.UVS);
            double dfSWS = Math.Log(adaptedStimulusOne.SWS / adaptedStimulusTwo.SWS);
            double dfMWS = Math.Log(adaptedStimulusOne.MWS / adaptedStimulusTwo.MWS);
            double dfLWS = Math.Log(adaptedStimulusOne.LWS / adaptedStimulusTwo.LWS);

            //e_i = receptor noise for channel i
            double eUVS = receptorNoise.UVS;
            double eSWS = receptorNoise.SWS;
            double eMWS = receptorNoise.MWS;
            double eLWS = receptorNoise.LWS;

            //e_i^2
            double eUVSsqr = eUVS * eUVS;
            double eSWSsqr = eSWS * eSWS;
            double eMWSsqr = eMWS * eMWS;
            double eLWSsqr = eLWS * eLWS;

            //df_i - df_j
            double dfUVS_SWS = dfUVS - dfSWS;
            double dfUVS_MWS = dfUVS - dfMWS;
            double dfUVS_LWS = dfUVS - dfLWS;
            double dfSWS_MWS = dfSWS - dfMWS;
            double dfSWS_LWS = dfSWS - dfLWS;
            double dfMWS_LWS = dfMWS - dfLWS;

            //DeltaS nominator
            double nominator = 
            (eUVSsqr * eSWSsqr * dfUVS_SWS * dfUVS_SWS) + 
            (eUVSsqr * eMWSsqr * dfUVS_MWS * dfUVS_MWS) + 
            (eUVSsqr * eLWSsqr * dfUVS_LWS * dfUVS_LWS) +
            (eSWSsqr * eMWSsqr * dfSWS_MWS * dfSWS_MWS) + 
            (eSWSsqr * eLWSsqr * dfSWS_LWS * dfSWS_LWS) + 
            (eMWSsqr * eLWSsqr * dfMWS_LWS * dfMWS_LWS);

            //DeltaS denominator
            double denominator = 
            (eUVSsqr * eSWSsqr * eMWSsqr) +
            (eUVSsqr * eSWSsqr * eLWSsqr) +
            (eUVSsqr * eMWSsqr * eLWSsqr) +
            (eSWSsqr * eMWSsqr * eLWSsqr);

            //DeltaS
            return Math.Sqrt(nominator / denominator);
        }
        
        /// <summary>
        /// Throws an ArgumentOutOfRangeException if any of the values in the TetraChromResponse are not positive.
        /// </summary>
        public static void ThrowIfNotPositive(TetraChromResponse response, string paramName)
        {
            
            if(response.UVS <= 0.0 || response.SWS <= 0.0 || response.MWS <= 0.0 || response.LWS <= 0.0)
                throw new ArgumentOutOfRangeException($"{paramName} values have to be positive");
        }
    }
}
