using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_3
{
    /// <summary>
    /// Represents one candlestick row from a stock CSV file.
    /// (Date, Open, High, Low, Close, Volume)
    /// </summary>
    public class aCandlestick
    {
        // Public properties so the DataGridView can auto-generate columns from them
        public DateTime Date { get; set; }
        public decimal Open { get; set; }
        public decimal High { get; set; }
        public decimal Low { get; set; }
        public decimal Close { get; set; }
        public ulong Volume { get; set; }

        /// <summary>
        /// Initializes a new instance of the aCandlestick class (Default constructor)
        /// </summary>
        public aCandlestick() { }

        /// <summary>
        ///  Initializes a new instance of the aCandlestick class using the specified date, open, high, low, close
        /// prices, and trading volume.
        /// </summary>
        /// <param name="date">The date and time representing the period for which the candlestick's price and volume data apply.</param>
        /// <param name="open">The opening price of the asset at the start of the specified period.</param>
        /// <param name="high">The highest price reached by the asset during the specified period.</param>
        /// <param name="low">The lowest price reached by the asset during the specified period.</param>
        /// <param name="close">The closing price of the asset at the end of the specified period.</param>
        /// <param name="volume">The total volume of the asset traded during the specified period.</param>
        public aCandlestick(DateTime date, decimal open, decimal high, decimal low, decimal close, ulong volume)
        {
            this.Date = date;
            this.Open = open;
            this.High = high;
            this.Low = low;
            this.Close = close;
            this.Volume = volume;
        }

        /// <summary>
        ///  Initializes a new instance of the <see cref="aCandlestick"/> class by copying the values from the specified
        /// source candlestick.
        /// </summary>
        /// <remarks>This constructor creates a deep copy of the provided source candlestick, ensuring
        /// that the new instance has the same property values as the original.</remarks>
        /// <param name="sourceCandlestick">The source <see cref="aCandlestick"/> instance from which to copy property values. This parameter cannot be
        /// null.</param>
        public aCandlestick(aCandlestick sourceCandlestick)
        {
            Date = sourceCandlestick.Date;
            Open = sourceCandlestick.Open;
            High = sourceCandlestick.High;
            Low = sourceCandlestick.Low;
            Close = sourceCandlestick.Close;
            Volume = sourceCandlestick.Volume;
        }

        /// <summary>
        ///  Initializes a new instance of the aCandlestick class by parsing a comma-separated string containing
        /// candlestick data.
        /// </summary>
        /// <remarks>This constructor expects the input string to be formatted correctly; otherwise, it
        /// will throw an exception. The date is parsed from the first 10 characters of the string, and the open, high,
        /// low, close prices are rounded to two decimal places.</remarks>
        /// <param name="line">The input string containing candlestick data in the format 'yyyy-MM-dd,open,high,low,close,volume'.</param>
        /// <exception cref="ArgumentException">Thrown if the input string does not contain at least six values after parsing.</exception>
        public aCandlestick(String line)
        {
            // Split the input line by commas and quotes, removing any empty entries
            var separators = new char[] { ',', '\"' };
            var values = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            // Validate that we have at least 6 values (Date, Open, High, Low, Close, Volume)
            if (values.Length < 6)
                throw new ArgumentException($"Invalid data format. Expected at least 6 values, got {values.Length}.");

            // Parse the date from the first 10 characters of the first value, using the "yyyy-MM-dd" format
            Date = DateTime.ParseExact(values[0].Substring(0, 10), "yyyy-MM-dd", CultureInfo.InvariantCulture);

            // Parse the open, high, low, and close prices as decimals and round them to 2 decimal places
            Open = Math.Round(decimal.Parse(values[1]), 2);
            High = Math.Round(decimal.Parse(values[2]), 2);
            Low = Math.Round(decimal.Parse(values[3]), 2);
            Close = Math.Round(decimal.Parse(values[4]), 2);

            // Parse the volume as an unsigned long integer
            Volume = ulong.Parse(values[5]);
        }
    }
}
