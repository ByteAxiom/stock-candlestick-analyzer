using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_3
{
    public class recognizer_MarubozuBearish : aRecognizer
    {
        public recognizer_MarubozuBearish() : base(1, "Bearish Marubozu") { }

        public override bool Matches(List<aSmartCandlestick> candlesticks)
        {
            aSmartCandlestick candlestick = candlesticks[0];

            return (candlestick.Range == candlestick.BodyRange) && (candlestick.isBearish);
        }
    }
}
