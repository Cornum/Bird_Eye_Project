using System;

namespace VisionCore
{
    /// <summary>
    /// 4-channel response of a tetrachromatic system 
    /// (UVS - ultraviolet, SWS - short-wavelength, MWS - medium-wavelength, LWS - long-wavelength)
    /// </summary>
    public readonly struct TetraChromResponse : IEquatable<TetraChromResponse>
    {
        public readonly double UVS;
        public readonly double SWS;
        public readonly double MWS;
        public readonly double LWS;

        public TetraChromResponse(double uvs, double sws, double mws, double lws)
        {
            UVS = uvs;
            SWS = sws;
            MWS = mws;
            LWS = lws;
        }

        public static readonly TetraChromResponse Zero = new TetraChromResponse(0.0, 0.0, 0.0, 0.0);
        
        public static TetraChromResponse operator /(TetraChromResponse response, TetraChromResponse divisor)
        {
            return new TetraChromResponse(
                response.UVS / divisor.UVS,
                response.SWS / divisor.SWS,
                response.MWS / divisor.MWS,
                response.LWS / divisor.LWS
            );
        }
        public bool Equals(TetraChromResponse other)
        {
            return UVS == other.UVS && SWS == other.SWS && MWS == other.MWS && LWS == other.LWS;
        }
        public override bool Equals(object obj)
        {
            return obj is TetraChromResponse other && Equals(other);
        }
        public override int GetHashCode() => HashCode.Combine(UVS, SWS, MWS, LWS);
    }
}