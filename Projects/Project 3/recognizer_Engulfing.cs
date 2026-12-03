using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_3
{
    public class recognizer_Engulfing : aRecognizer
    {
        public recognizer_Engulfing() : base(2, "Engulfing") { }

        public override bool Matches(List<aSmartCandlestick> candlesticks)
        {
            aSmartCandlestick sc0 = candlesticks[0];
            aSmartCandlestick sc1 = candlesticks[1];

            return (sc1.BodyTop > sc0.BodyTop) && (sc1.BodyBottom < sc0.BodyBottom) && ((sc0.isBearish && sc1.isBullish) || (sc0.isBullish && sc1.isBearish));
        }
    }
}
