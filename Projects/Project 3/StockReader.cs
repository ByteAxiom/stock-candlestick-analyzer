using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_3
{
    /// <summary>
    /// Provides functionality to read candlestick data from a CSV file and convert each row into a candlestick object.
    /// </summary>
    public class StockReader
    {
        /// <summary>
        /// Reads candlestick data from a CSV file and returns a list of aCandlestick objects.
        /// </summary>
        /// <param name="filePath">The path to the CSV file containing candlestick data. The file must exist and be accessible for reading.</param>
        /// <returns>A list of aCandlestick objects populated with data from the CSV file. The list will be empty if no valid data is found.</returns>
        public List<aCandlestick> ReadCandlesticksFromCsv(String filePath)
        {
            // This list will hold all the candlestick objects we create from the CSV data
            var candlesticks = new List<aCandlestick>();

            // Open the file for reading
            using (var reader = new StreamReader(filePath))
            {
                // Read the first line, which is the header, and ignore it
                var header = reader.ReadLine();

                // Loop through the rest of the lines until we reach the end of the file
                while (!reader.EndOfStream)
                {
                    // Read the next line from the file
                    var line = reader.ReadLine();

                    // If the line is null, skip it and continue to the next iteration of the loop
                    if (line == null)
                        continue;

                    // Create a new aCandlestick object using the line we just read
                    var candlestick = new aCandlestick(line);

                    // Add the newly created candlestick object to our list of candlesticks
                    candlesticks.Add(candlestick);
                }
            }

            // After we've read all the lines and created candlestick objects, we return the list to the caller
            return candlesticks;
        }
    }
}