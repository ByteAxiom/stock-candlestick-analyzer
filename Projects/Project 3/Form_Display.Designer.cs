namespace Project_3
{
    partial class Form_Display
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.TextAnnotation textAnnotation1 = new System.Windows.Forms.DataVisualization.Charting.TextAnnotation();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_Display));
            this.openFileDialog_SelectStock = new System.Windows.Forms.OpenFileDialog();
            this.EndDate_Label = new System.Windows.Forms.Label();
            this.StartDate_Label = new System.Windows.Forms.Label();
            this.dateTimePicker_StartDate = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker_EndDate = new System.Windows.Forms.DateTimePicker();
            this.button_SelectStock = new System.Windows.Forms.Button();
            this.button_RefreshDateRange = new System.Windows.Forms.Button();
            this.tableLayoutPanel_IntereactiveControls = new System.Windows.Forms.TableLayoutPanel();
            this.label_ComboBox = new System.Windows.Forms.Label();
            this.comboBox_SelectPattern = new System.Windows.Forms.ComboBox();
            this.checkBox_KeepAnnotations = new System.Windows.Forms.CheckBox();
            this.chart_StockData = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.aCandlestickBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.tableLayoutPanel_IntereactiveControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart_StockData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.aCandlestickBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // openFileDialog_SelectStock
            // 
            this.openFileDialog_SelectStock.FileName = "ABBV_daily.csv";
            this.openFileDialog_SelectStock.Filter = "Daily Stocks|*_daily.csv|Weekly Stocks|*_weekly.csv|Monthly Stocks|*_monthly.csv|" +
    "Yearly Stocks|*_yearly.csv|All CSV Files|*.csv";
            this.openFileDialog_SelectStock.Multiselect = true;
            this.openFileDialog_SelectStock.FileOk += new System.ComponentModel.CancelEventHandler(this.openFileDialog_SelectStock_FileOk);
            // 
            // EndDate_Label
            // 
            this.EndDate_Label.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.EndDate_Label.AutoSize = true;
            this.EndDate_Label.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.EndDate_Label.Location = new System.Drawing.Point(304, 95);
            this.EndDate_Label.Name = "EndDate_Label";
            this.EndDate_Label.Size = new System.Drawing.Size(64, 17);
            this.EndDate_Label.TabIndex = 4;
            this.EndDate_Label.Text = "End Date:";
            // 
            // StartDate_Label
            // 
            this.StartDate_Label.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.StartDate_Label.AutoSize = true;
            this.StartDate_Label.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StartDate_Label.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.StartDate_Label.Location = new System.Drawing.Point(299, 47);
            this.StartDate_Label.Name = "StartDate_Label";
            this.StartDate_Label.Size = new System.Drawing.Size(69, 17);
            this.StartDate_Label.TabIndex = 2;
            this.StartDate_Label.Text = "Start Date:";
            // 
            // dateTimePicker_StartDate
            // 
            this.dateTimePicker_StartDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.dateTimePicker_StartDate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dateTimePicker_StartDate.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dateTimePicker_StartDate.Location = new System.Drawing.Point(374, 43);
            this.dateTimePicker_StartDate.Name = "dateTimePicker_StartDate";
            this.dateTimePicker_StartDate.Size = new System.Drawing.Size(250, 25);
            this.dateTimePicker_StartDate.TabIndex = 3;
            this.dateTimePicker_StartDate.Value = new System.DateTime(2021, 1, 28, 0, 0, 0, 0);
            // 
            // dateTimePicker_EndDate
            // 
            this.dateTimePicker_EndDate.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.dateTimePicker_EndDate.CalendarForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.dateTimePicker_EndDate.CalendarTitleBackColor = System.Drawing.SystemColors.ControlText;
            this.dateTimePicker_EndDate.CalendarTitleForeColor = System.Drawing.SystemColors.ButtonFace;
            this.dateTimePicker_EndDate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dateTimePicker_EndDate.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.dateTimePicker_EndDate.Location = new System.Drawing.Point(374, 91);
            this.dateTimePicker_EndDate.Name = "dateTimePicker_EndDate";
            this.dateTimePicker_EndDate.Size = new System.Drawing.Size(250, 25);
            this.dateTimePicker_EndDate.TabIndex = 5;
            this.dateTimePicker_EndDate.Value = new System.DateTime(2021, 2, 28, 0, 0, 0, 0);
            // 
            // button_SelectStock
            // 
            this.button_SelectStock.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.button_SelectStock.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.button_SelectStock.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_SelectStock.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.button_SelectStock.ForeColor = System.Drawing.SystemColors.ControlText;
            this.button_SelectStock.Location = new System.Drawing.Point(97, 54);
            this.button_SelectStock.Name = "button_SelectStock";
            this.tableLayoutPanel_IntereactiveControls.SetRowSpan(this.button_SelectStock, 2);
            this.button_SelectStock.Size = new System.Drawing.Size(157, 52);
            this.button_SelectStock.TabIndex = 0;
            this.button_SelectStock.Text = "Select Stock";
            this.button_SelectStock.UseVisualStyleBackColor = false;
            this.button_SelectStock.Click += new System.EventHandler(this.button_SelectStock_Click);
            // 
            // button_RefreshDateRange
            // 
            this.button_RefreshDateRange.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.button_RefreshDateRange.Cursor = System.Windows.Forms.Cursors.Hand;
            this.button_RefreshDateRange.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.button_RefreshDateRange.Location = new System.Drawing.Point(647, 36);
            this.button_RefreshDateRange.Name = "button_RefreshDateRange";
            this.tableLayoutPanel_IntereactiveControls.SetRowSpan(this.button_RefreshDateRange, 2);
            this.button_RefreshDateRange.Size = new System.Drawing.Size(92, 89);
            this.button_RefreshDateRange.TabIndex = 6;
            this.button_RefreshDateRange.Text = "Refresh";
            this.button_RefreshDateRange.UseVisualStyleBackColor = true;
            this.button_RefreshDateRange.Click += new System.EventHandler(this.button_RefreshDateRange_Click);
            // 
            // tableLayoutPanel_IntereactiveControls
            // 
            this.tableLayoutPanel_IntereactiveControls.ColumnCount = 8;
            this.tableLayoutPanel_IntereactiveControls.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40.28213F));
            this.tableLayoutPanel_IntereactiveControls.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.269592F));
            this.tableLayoutPanel_IntereactiveControls.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel_IntereactiveControls.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel_IntereactiveControls.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 17F));
            this.tableLayoutPanel_IntereactiveControls.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel_IntereactiveControls.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 6.583072F));
            this.tableLayoutPanel_IntereactiveControls.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46.8652F));
            this.tableLayoutPanel_IntereactiveControls.Controls.Add(this.button_RefreshDateRange, 5, 1);
            this.tableLayoutPanel_IntereactiveControls.Controls.Add(this.dateTimePicker_EndDate, 3, 2);
            this.tableLayoutPanel_IntereactiveControls.Controls.Add(this.button_SelectStock, 0, 1);
            this.tableLayoutPanel_IntereactiveControls.Controls.Add(this.dateTimePicker_StartDate, 3, 1);
            this.tableLayoutPanel_IntereactiveControls.Controls.Add(this.StartDate_Label, 2, 1);
            this.tableLayoutPanel_IntereactiveControls.Controls.Add(this.EndDate_Label, 2, 2);
            this.tableLayoutPanel_IntereactiveControls.Controls.Add(this.label_ComboBox, 7, 0);
            this.tableLayoutPanel_IntereactiveControls.Controls.Add(this.comboBox_SelectPattern, 7, 1);
            this.tableLayoutPanel_IntereactiveControls.Controls.Add(this.checkBox_KeepAnnotations, 7, 2);
            this.tableLayoutPanel_IntereactiveControls.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutPanel_IntereactiveControls.Location = new System.Drawing.Point(0, 595);
            this.tableLayoutPanel_IntereactiveControls.Name = "tableLayoutPanel_IntereactiveControls";
            this.tableLayoutPanel_IntereactiveControls.RowCount = 4;
            this.tableLayoutPanel_IntereactiveControls.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 19.87952F));
            this.tableLayoutPanel_IntereactiveControls.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 28.31325F));
            this.tableLayoutPanel_IntereactiveControls.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 30.12048F));
            this.tableLayoutPanel_IntereactiveControls.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 21.68675F));
            this.tableLayoutPanel_IntereactiveControls.Size = new System.Drawing.Size(1084, 166);
            this.tableLayoutPanel_IntereactiveControls.TabIndex = 0;
            // 
            // label_ComboBox
            // 
            this.label_ComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label_ComboBox.AutoSize = true;
            this.label_ComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.label_ComboBox.Location = new System.Drawing.Point(787, 17);
            this.label_ComboBox.Name = "label_ComboBox";
            this.label_ComboBox.Size = new System.Drawing.Size(93, 16);
            this.label_ComboBox.TabIndex = 9;
            this.label_ComboBox.Text = "Select Pattern:";
            // 
            // comboBox_SelectPattern
            // 
            this.comboBox_SelectPattern.Cursor = System.Windows.Forms.Cursors.Hand;
            this.comboBox_SelectPattern.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_SelectPattern.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboBox_SelectPattern.FormattingEnabled = true;
            this.comboBox_SelectPattern.IntegralHeight = false;
            this.comboBox_SelectPattern.ItemHeight = 16;
            this.comboBox_SelectPattern.Location = new System.Drawing.Point(787, 36);
            this.comboBox_SelectPattern.Name = "comboBox_SelectPattern";
            this.comboBox_SelectPattern.Size = new System.Drawing.Size(205, 24);
            this.comboBox_SelectPattern.TabIndex = 7;
            this.comboBox_SelectPattern.SelectedIndexChanged += new System.EventHandler(this.comboBox_SelectPattern_SelectedIndexChanged);
            // 
            // checkBox_KeepAnnotations
            // 
            this.checkBox_KeepAnnotations.AutoSize = true;
            this.checkBox_KeepAnnotations.Cursor = System.Windows.Forms.Cursors.Hand;
            this.checkBox_KeepAnnotations.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBox_KeepAnnotations.Location = new System.Drawing.Point(787, 82);
            this.checkBox_KeepAnnotations.Name = "checkBox_KeepAnnotations";
            this.checkBox_KeepAnnotations.Size = new System.Drawing.Size(131, 20);
            this.checkBox_KeepAnnotations.TabIndex = 8;
            this.checkBox_KeepAnnotations.Text = "Keep Annotations";
            this.checkBox_KeepAnnotations.UseVisualStyleBackColor = true;
            // 
            // chart_StockData
            // 
            textAnnotation1.ForeColor = System.Drawing.Color.Gray;
            textAnnotation1.Name = "TextAnnotation";
            textAnnotation1.Text = "TextAnnotation1";
            this.chart_StockData.Annotations.Add(textAnnotation1);
            chartArea1.AxisX.LineColor = System.Drawing.Color.DimGray;
            chartArea1.AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea1.AxisY.IsStartedFromZero = false;
            chartArea1.AxisY.LabelStyle.Format = "C2";
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea1.AxisY.Title = "Stock Price";
            chartArea1.AxisY.TitleFont = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.Name = "ChartArea_OHLC";
            chartArea2.AlignWithChartArea = "ChartArea_OHLC";
            chartArea2.AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea2.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            chartArea2.AxisY.Title = "Volume";
            chartArea2.AxisY.TitleFont = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold);
            chartArea2.Name = "ChartArea_Volume";
            this.chart_StockData.ChartAreas.Add(chartArea1);
            this.chart_StockData.ChartAreas.Add(chartArea2);
            this.chart_StockData.DataSource = this.aCandlestickBindingSource;
            this.chart_StockData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chart_StockData.Location = new System.Drawing.Point(0, 0);
            this.chart_StockData.Name = "chart_StockData";
            series1.BorderWidth = 2;
            series1.ChartArea = "ChartArea_OHLC";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Candlestick;
            series1.Color = System.Drawing.Color.Black;
            series1.CustomProperties = "PriceDownColor=Red, PriceUpColor=LimeGreen";
            series1.IsXValueIndexed = true;
            series1.Legend = "Legend2";
            series1.Name = "Series_OHLC";
            series1.XValueMember = "Date";
            series1.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Date;
            series1.YValueMembers = "High,Low,Open,Close";
            series1.YValuesPerPoint = 4;
            series2.ChartArea = "ChartArea_Volume";
            series2.Color = System.Drawing.Color.SteelBlue;
            series2.IsXValueIndexed = true;
            series2.Legend = "Legend2";
            series2.Name = "Series_Volume";
            series2.XValueMember = "Date";
            series2.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Date;
            series2.YValueMembers = "Volume";
            series2.YValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.UInt64;
            this.chart_StockData.Series.Add(series1);
            this.chart_StockData.Series.Add(series2);
            this.chart_StockData.Size = new System.Drawing.Size(1084, 595);
            this.chart_StockData.TabIndex = 2;
            // 
            // Form_Display
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLight;
            this.ClientSize = new System.Drawing.Size(1084, 761);
            this.Controls.Add(this.chart_StockData);
            this.Controls.Add(this.tableLayoutPanel_IntereactiveControls);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1100, 800);
            this.Name = "Form_Display";
            this.tableLayoutPanel_IntereactiveControls.ResumeLayout(false);
            this.tableLayoutPanel_IntereactiveControls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart_StockData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.aCandlestickBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.BindingSource aCandlestickBindingSource;
        private System.Windows.Forms.OpenFileDialog openFileDialog_SelectStock;
        private System.Windows.Forms.Label EndDate_Label;
        private System.Windows.Forms.Label StartDate_Label;
        private System.Windows.Forms.DateTimePicker dateTimePicker_StartDate;
        private System.Windows.Forms.DateTimePicker dateTimePicker_EndDate;
        private System.Windows.Forms.Button button_SelectStock;
        private System.Windows.Forms.Button button_RefreshDateRange;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel_IntereactiveControls;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart_StockData;
        private System.Windows.Forms.ComboBox comboBox_SelectPattern;
        private System.Windows.Forms.CheckBox checkBox_KeepAnnotations;
        private System.Windows.Forms.Label label_ComboBox;
    }
}

