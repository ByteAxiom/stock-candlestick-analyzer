using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_3
{
    public class recognizer_MarubozuBullish : aRecognizer
    {
        public recognizer_MarubozuBullish() : base(1, "Bullish Marubozu") { }

        public override bool Matches(List<aSmartCandlestick> candlesticks)
        {
            aSmartCandlestick candlestick = candlesticks[0];

            return (candlestick.Range == candlestick.BodyRange) && (candlestick.isBullish);
        }
    }
}
