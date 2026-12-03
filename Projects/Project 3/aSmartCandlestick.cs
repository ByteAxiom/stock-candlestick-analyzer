using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_3
{
    /// <summary>
    /// Represents a candlestick with additional computed properties for analyzing price movement and candlestick
    /// characteristics.
    /// </summary>
    /// <remarks>This class extends aCandlestick by providing computed fields such as range, body range, and
    /// indicators for bullish or bearish patterns. It is useful for technical analysis scenarios where enhanced
    /// candlestick metrics are required.</remarks>
    public class aSmartCandlestick : aCandlestick
    {
        // ****** Computed fields ******
        public decimal Range;
        public decimal BodyRange;
        public decimal BodyTop;
        public decimal BodyBottom;
        public decimal UpperRange;
        public decimal LowerRange;

        // Indicators for bullish or bearish patterns
        public bool isBullish;
        public bool isBearish;

        /// <summary>
        /// Initializes a new instance of the aSmartCandlestick class.
        /// </summary>
        public aSmartCandlestick() : base() { }


        /// <summary>
        /// Initializes a new instance of the aSmartCandlestick class with the specified date, price values, and volume.
        /// </summary>
        /// <param name="Date">The date and time associated with the candlestick data.</param>
        /// <param name="Open">The opening price for the specified date.</param>
        /// <param name="High">The highest price reached during the specified date.</param>
        /// <param name="Low">The lowest price reached during the specified date.</param>
        /// <param name="Close">The closing price for the specified date.</param>
        /// <param name="Volume">The total trading volume for the specified date.</param>
        public aSmartCandlestick(DateTime Date, decimal Open, decimal High, decimal Low, decimal Close, ulong Volume) : base(Date, Open, High, Low, Close, Volume)
        {
            ComputeRanges();
        }


        /// <summary>
        /// Initializes a new instance of the aSmartCandlestick class using the specified string representation.
        /// </summary>
        /// <param name="s">The string representation used to initialize the candlestick.</param>
        public aSmartCandlestick(string s) : base(s)
        {
            ComputeRanges();
        }


        /// <summary>
        /// Initializes a new instance of the aSmartCandlestick class using the specified candlestick data.
        /// </summary>
        /// <param name="c">The candlestick data used to initialize this instance. Cannot be null.</param>
        public aSmartCandlestick(aCandlestick c) : base(c)
        {
            ComputeRanges();
        }


        /// <summary>
        /// Calculates and updates the price ranges and candlestick body characteristics based on the current open,
        /// close, high, and low values.
        /// </summary>
        /// <remarks>This method updates related fields such as range, body range, body top and bottom,
        /// upper and lower wicks, and bullish or bearish state. Call this method after modifying price values to ensure
        /// all dependent properties are consistent.</remarks>
        private void ComputeRanges()
        {
            Range = High - Low;
            BodyRange = Math.Abs(Open - Close);
            BodyTop = Math.Max(Open, Close);
            BodyBottom = Math.Min(Open, Close);
            UpperRange = High - BodyTop;
            LowerRange = BodyBottom - Low;

            isBullish = Close > Open;
            isBearish = Close < Open;
        }


        /// <summary>
        /// Converts a list of aCandlestick objects to a list of aSmartCandlestick objects.
        /// </summary>
        /// <param name="candlesticks">The list of aCandlestick objects to convert. Cannot be null.</param>
        /// <returns>A list of aSmartCandlestick objects created from the input candlesticks. The list will be empty if the input
        /// list is empty.</returns>
        public static List<aSmartCandlestick> ConvertList(List<aCandlestick> candlesticks)
        {
            List<aSmartCandlestick> sc = new List<aSmartCandlestick>();
            // Convert each aCandlestick to an aSmartCandlestick
            foreach (aCandlestick c in candlesticks)
                sc.Add(new aSmartCandlestick(c));
            return sc;
        }
    }
}