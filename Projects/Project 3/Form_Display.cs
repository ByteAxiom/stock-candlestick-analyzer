using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Project_3
{
    public partial class Form_Display : Form
    {
        private List<aCandlestick> storedCandlesticks;
        private List<aCandlestick> filteredCandlesticks;
        private List<aRecognizer> recognizerList;

        /// <summary>
        /// Initializes a new instance of the Form_Display class.
        /// </summary>
        /// <remarks>This constructor sets up the form and prepares any necessary recognizers for use.
        /// Call this constructor to create and display the form.</remarks>
        public Form_Display()
        {
            InitializeComponent();
            InitializeRecognizers();
        }


        /// <summary>
        /// Initializes a new instance of the Form_Display class with the specified file and date range.
        /// </summary>
        /// <param name="fileName">The path to the file to be loaded and displayed.</param>
        /// <param name="startDate">The start date for the data to be displayed.</param>
        /// <param name="endDate">The end date for the data to be displayed.</param>
        public Form_Display(string fileName, DateTime startDate, DateTime endDate)
        {
            InitializeComponent();
            InitializeRecognizers();

            dateTimePicker_StartDate.Value = startDate;
            dateTimePicker_EndDate.Value = endDate;
            LoadStock(fileName);
        }


        /// <summary>
        /// Initializes the collection of candlestick pattern recognizers and populates the pattern selection list.
        /// </summary>
        /// <remarks>Call this method to set up the available pattern recognizers before performing
        /// pattern detection. This method should be invoked before any operations that depend on the recognizer list or
        /// the pattern selection UI.</remarks>
        private void InitializeRecognizers()
        {
            recognizerList = new List<aRecognizer>();

            recognizer_Marubozu marubozu = new recognizer_Marubozu();
            recognizer_MarubozuBullish marubozuBullish = new recognizer_MarubozuBullish();
            recognizer_MarubozuBearish marubozuBearish = new recognizer_MarubozuBearish();
            recognizer_Engulfing engulfing = new recognizer_Engulfing();
            recognizer_EngulfingBullish engulfingBullish = new recognizer_EngulfingBullish();
            recognizer_EngulfingBearish engulfingBearish = new recognizer_EngulfingBearish();

            recognizerList.Add(marubozu);
            recognizerList.Add(marubozuBullish);
            recognizerList.Add(marubozuBearish);
            recognizerList.Add(engulfing);
            recognizerList.Add(engulfingBullish);
            recognizerList.Add(engulfingBearish);

            // Populate the pattern selection combo box with the names of the recognizers
            foreach (aRecognizer recognizer in recognizerList)
                comboBox_SelectPattern.Items.Add(recognizer.PatternName);

            comboBox_SelectPattern.Items.Add("None");

        }


        /// <summary>
        /// Loads candlestick stock data from the specified CSV file and updates the form's display.
        /// </summary>
        /// <param name="fileName">The path to the CSV file containing candlestick stock data. Cannot be null or empty.</param>
        private void LoadStock(string fileName)
        {
            this.Text = Path.GetFileName(fileName);
            StockReader stockReader = new StockReader();
            storedCandlesticks = stockReader.ReadCandlesticksFromCsv(fileName);
            FilterByDate();
        }


        /// <summary>
        /// Handles the Click event of the Select Stock button and displays the file selection dialog.
        /// </summary>
        /// <param name="sender">The source of the event, typically the Select Stock button.</param>
        /// <param name="e">An EventArgs object that contains the event data.</param>
        private void button_SelectStock_Click(object sender, EventArgs e)
        {
            openFileDialog_SelectStock.ShowDialog();
        }


        /// <summary>
        /// Handles the FileOk event for the stock selection file dialog.
        /// </summary>
        /// <param name="sender">The source of the event, typically the OpenFileDialog instance.</param>
        /// <param name="e">A CancelEventArgs that contains the event data.</param>
        private void openFileDialog_SelectStock_FileOk(object sender, CancelEventArgs e)
        {
            HandleSelectedStock();
        }


        /// <summary>
        /// Handles the Click event of the Refresh Date Range button to update the displayed data based on the selected
        /// date range.
        /// </summary>
        /// <param name="sender">The source of the event, typically the Refresh Date Range button.</param>
        /// <param name="e">An EventArgs object that contains the event data.</param>
        private void button_RefreshDateRange_Click(object sender, EventArgs e)
        {
            if (storedCandlesticks == null)
                return;

            FilterByDate();
        }


        /// <summary>
        /// Filters the stored candlestick data to include only entries within the selected date range and updates the
        /// chart data source.
        /// </summary>
        /// <remarks>The method uses the start and end dates selected in the date pickers to determine the
        /// range. Only candlesticks with dates greater than or equal to the start date and less than or equal to the
        /// end date are included. The chart is refreshed to display the filtered data.</remarks>
        private void FilterByDate()
        {
            // Clear existing annotations from the chart to ensure that only relevant annotations are displayed for the new date range.
            chart_StockData.Annotations.Clear();

            DateTime start = dateTimePicker_StartDate.Value.Date;
            DateTime end = dateTimePicker_EndDate.Value.Date;

            filteredCandlesticks = new List<aCandlestick>();

            foreach (aCandlestick candlestick in storedCandlesticks)
            {
                if (candlestick.Date.Date > end)
                    break;

                if (candlestick.Date.Date >= start)
                    filteredCandlesticks.Add(candlestick);
            }

            // Update the chart's data source with the filtered list of candlesticks and refresh the display
            chart_StockData.DataSource = filteredCandlesticks;
            chart_StockData.DataBind();

            // Reset the pattern selection ComboBox to "None" to indicate that no pattern is currently selected after filtering the data by date
            comboBox_SelectPattern.SelectedItem = "None";
        }


        /// <summary>
        /// Handles the selection of stock files by loading the first selected file and opening additional forms for any
        /// other selected files.
        /// </summary>
        /// <remarks>Displays an error message if a selected file cannot be loaded. Each additional
        /// selected file is opened in a new form with the specified date range.</remarks>
        private void HandleSelectedStock()
        {
            try
            {
                LoadStock(openFileDialog_SelectStock.FileNames[0]);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load file:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // For each additional selected file beyond the first, create and show a new Form_Display instance with the same date range.
            for (int i = 1; i < openFileDialog_SelectStock.FileNames.Length; i++)
            {
                string otherFile = openFileDialog_SelectStock.FileNames[i];
                Form_Display newForm = new Form_Display(otherFile, dateTimePicker_StartDate.Value, dateTimePicker_EndDate.Value);
                newForm.Show();
            }
        }


        /// <summary>
        /// Handles the event that occurs when the selected pattern in the pattern selection ComboBox changes, updating
        /// chart annotations to reflect the newly selected pattern.
        /// </summary>
        /// <remarks>If the 'Keep Annotations' checkbox is not checked, existing chart annotations are
        /// cleared before adding new annotations for the selected pattern.</remarks>
        /// <param name="sender">The source of the event, typically the pattern selection ComboBox.</param>
        /// <param name="e">An EventArgs object that contains the event data.</param>
        private void comboBox_SelectPattern_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = comboBox_SelectPattern.SelectedIndex;   // Get the index of the selected pattern from the ComboBox

            // If the 'Keep Annotations' checkbox is not checked, clear all existing annotations from the chart before adding new ones for the selected pattern
            if (!checkBox_KeepAnnotations.Checked)
                chart_StockData.Annotations.Clear();

            // If the selected pattern is "None", clear all annotations from the chart and exit the method
            if (comboBox_SelectPattern.SelectedItem.ToString() == "None")
            {
                chart_StockData.Annotations.Clear();
                return;
            }

            // Convert the filtered list of aCandlestick objects to a list of aSmartCandlestick objects, which may contain additional properties useful for pattern recognition.
            List<aSmartCandlestick> smartCandlesticks = aSmartCandlestick.ConvertList(filteredCandlesticks);

            // Use the selected recognizer to identify matching patterns in the list of aSmartCandlestick objects, returning a list of indices where matches are found.
            List<int> matchingIndices = recognizerList[index].RecognizePattern(smartCandlesticks);

            // For each index in the list of matching indices, create a new TextAnnotation with the pattern name and anchor it to the corresponding data point on the chart. Add the annotation to the chart's Annotations collection.
            foreach (int i in matchingIndices)
            {
                TextAnnotation annotation = new TextAnnotation();

                annotation.Text = recognizerList[index].PatternName;
                annotation.AnchorDataPoint = chart_StockData.Series["Series_OHLC"].Points[i];
                annotation.AnchorOffsetY = 3;
                chart_StockData.Annotations.Add(annotation);

                ArrowAnnotation arrow = new ArrowAnnotation();
                arrow.AnchorDataPoint = chart_StockData.Series["Series_OHLC"].Points[i];
                arrow.Height = -3;
                arrow.Width = 0;
                arrow.LineColor = Color.Black;
                chart_StockData.Annotations.Add(arrow);
            }

            chart_StockData.Refresh();
        }
    }
}
