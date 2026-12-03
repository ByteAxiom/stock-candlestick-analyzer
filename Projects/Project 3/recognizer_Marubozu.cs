using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_3
{
    public class recognizer_Marubozu : aRecognizer
    {
        public recognizer_Marubozu() : base(1, "Marubozu") { }

        public override bool Matches(List<aSmartCandlestick> candlesticks)
        {
            aSmartCandlestick candlestick = candlesticks[0];

            return (candlestick.Range == candlestick.BodyRange);
        }
    }
}
