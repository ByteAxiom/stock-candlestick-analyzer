using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_3
{
    /// <summary>
    /// Provides an abstract base class for implementing pattern recognition algorithms on sequences of candlestick
    /// data.
    /// </summary>
    /// <remarks>Inherit from this class to define custom recognition logic by implementing the Matches method.
    /// The Recognize method applies the recognition logic to a sliding window of candlestick data and returns the
    /// indices where the pattern is detected.</remarks>
    public abstract class aRecognizer
    {
        private readonly int patternSize;
        public string PatternName { get; }

        // Initializes a new instance of the aRecognizer class with the specified pattern size and name.
        public aRecognizer(int patternSize, string patternName)
        {
            this.patternSize = patternSize;
            PatternName = patternName;
        }

        /// <summary>
        /// Determines whether the specified list of candlesticks matches the criteria defined by the implementation.
        /// </summary>
        /// <param name="candlesticks">The list of candlestick objects to evaluate against the matching criteria. Cannot be null.</param>
        /// <returns>true if the list matches the criteria; otherwise, false.</returns>
        public abstract bool Matches(List<aSmartCandlestick> candlesticks);


        /// <summary>
        /// Identifies and returns the indices of candlestick patterns that match specific criteria within the provided
        /// list.
        /// </summary>
        /// <remarks>The method examines consecutive segments of the input list and adds the index of the
        /// last candlestick in each segment that matches the recognition criteria. The recognition window size is
        /// determined by the recognizer's pattern size.</remarks>
        /// <param name="candlesticks">The list of candlestick objects to analyze for pattern recognition. Cannot be null.</param>
        /// <returns>A list of zero-based indices indicating the ending positions of recognized patterns in the input list. The
        /// list is empty if no patterns are found.</returns>
        public List<int> RecognizePattern(List<aSmartCandlestick> candlesticks)
        {
            List<int> matchingIndices = new List<int>(candlesticks.Count);

            for (int i = patternSize - 1; i < candlesticks.Count; ++i)
            {
                List<aSmartCandlestick> data = candlesticks.GetRange(i - (patternSize - 1), patternSize);

                if (Matches(data))
                    matchingIndices.Add(i);
            }

            return matchingIndices;
        }
    }
}
