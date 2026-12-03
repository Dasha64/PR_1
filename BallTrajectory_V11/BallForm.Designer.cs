namespace BallTrajectory_V11;

partial class BallForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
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
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
        System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
        System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
        System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
        System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
        System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
        System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
        System.Windows.Forms.DataVisualization.Charting.Series series5 = new System.Windows.Forms.DataVisualization.Charting.Series();
        System.Windows.Forms.DataVisualization.Charting.Series series6 = new System.Windows.Forms.DataVisualization.Charting.Series();
        _tips = new ToolTip(components);
        _timerAnim = new System.Windows.Forms.Timer(components);
        _pnlLeft = new Panel();
        _grpParams = new GroupBox();
        _lblV0 = new Label();
        _numV0 = new NumericUpDown();
        _lblAlpha = new Label();
        _numAlpha = new NumericUpDown();
        _lblH = new Label();
        _numH = new NumericUpDown();
        _lblG = new Label();
        _numG = new NumericUpDown();
        _trkV0 = new TrackBar();
        _trkAlpha = new TrackBar();
        _trkH = new TrackBar();
        _grpBall = new GroupBox();
        _chkDrag = new CheckBox();
        _lblMass = new Label();
        _numMass = new NumericUpDown();
        _lblRadius = new Label();
        _numRadius = new NumericUpDown();
        _lblCd = new Label();
        _numCd = new NumericUpDown();
        _grpActions = new GroupBox();
        _btnCalc = new Button();
        _btnAddCompare = new Button();
        _btnClearCompare = new Button();
        _btnExportChart = new Button();
        _btnExportWindow = new Button();
        _pnlRight = new Panel();
        _grpResults = new GroupBox();
        _lblResults = new Label();
        _chartTraj = new System.Windows.Forms.DataVisualization.Charting.Chart();
        _pnlAnim = new Panel();
        _btnPlay = new Button();
        _btnStopAnim = new Button();
        _trkTime = new TrackBar();
        _cmbSpeed = new ComboBox();
        _lblTime = new Label();
        _dgvCompare = new DataGridView();
        _colShow = new DataGridViewCheckBoxColumn();
        _colNum = new DataGridViewTextBoxColumn();
        _colV0 = new DataGridViewTextBoxColumn();
        _colAlpha = new DataGridViewTextBoxColumn();
        _colH = new DataGridViewTextBoxColumn();
        _colDrag = new DataGridViewTextBoxColumn();
        _colL = new DataGridViewTextBoxColumn();
        _colHmax = new DataGridViewTextBoxColumn();
        _colT = new DataGridViewTextBoxColumn();
        _pnlLeft.SuspendLayout();
        _grpParams.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_numV0).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_numAlpha).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_numH).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_numG).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_trkV0).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_trkAlpha).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_trkH).BeginInit();
        _grpBall.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_numMass).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_numRadius).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_numCd).BeginInit();
        _grpActions.SuspendLayout();
        _pnlRight.SuspendLayout();
        _grpResults.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_chartTraj).BeginInit();
        _pnlAnim.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)_trkTime).BeginInit();
        ((System.ComponentModel.ISupportInitialize)_dgvCompare).BeginInit();
        SuspendLayout();
        // 
        // _timerAnim
        // 
        _timerAnim.Interval = 20;
        _timerAnim.Tick += _timerAnim_Tick;
        // 
        // _tips
        // 
        _tips.AutoPopDelay = 10000;
        _tips.InitialDelay = 400;
        _tips.ReshowDelay = 100;
        // 
        // _pnlLeft
        // 
        _pnlLeft.Controls.Add(_grpParams);
        _pnlLeft.Controls.Add(_grpBall);
        _pnlLeft.Controls.Add(_grpActions);
        _pnlLeft.AutoScroll = true;
        _pnlLeft.Dock = DockStyle.Left;
        _pnlLeft.Location = new Point(0, 0);
        _pnlLeft.Margin = new Padding(4, 4, 4, 4);
        _pnlLeft.Name = "_pnlLeft";
        _pnlLeft.Padding = new Padding(8, 8, 8, 8);
        _pnlLeft.Size = new Size(275, 720);
        _pnlLeft.TabIndex = 0;
        // 
        // _grpParams
        // 
        _grpParams.Controls.Add(_lblV0);
        _grpParams.Controls.Add(_numV0);
        _grpParams.Controls.Add(_trkV0);
        _grpParams.Controls.Add(_lblAlpha);
        _grpParams.Controls.Add(_numAlpha);
        _grpParams.Controls.Add(_trkAlpha);
        _grpParams.Controls.Add(_lblH);
        _grpParams.Controls.Add(_numH);
        _grpParams.Controls.Add(_trkH);
        _grpParams.Controls.Add(_lblG);
        _grpParams.Controls.Add(_numG);
        _grpParams.Location = new Point(8, 8);
        _grpParams.Margin = new Padding(4, 4, 4, 4);
        _grpParams.Name = "_grpParams";
        _grpParams.Padding = new Padding(4, 4, 4, 4);
        _grpParams.Size = new Size(252, 272);
        _grpParams.TabIndex = 0;
        _grpParams.TabStop = false;
        _grpParams.Text = "Параметри удару";
        // 
        // _lblV0
        // 
        _lblV0.Location = new Point(12, 31);
        _lblV0.Margin = new Padding(4, 0, 4, 0);
        _lblV0.Name = "_lblV0";
        _lblV0.Size = new Size(120, 20);
        _lblV0.TabIndex = 0;
        _lblV0.Text = "Швидкість v₀ (м/с)";
        _lblV0.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _numV0
        // 
        _numV0.DecimalPlaces = 1;
        _numV0.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        _numV0.Location = new Point(140, 28);
        _numV0.Margin = new Padding(4, 4, 4, 4);
        _numV0.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
        _numV0.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _numV0.Name = "_numV0";
        _numV0.Size = new Size(100, 27);
        _numV0.TabIndex = 1;
        _numV0.TextAlign = HorizontalAlignment.Right;
        _numV0.Value = new decimal(new int[] { 25, 0, 0, 0 });
        _numV0.ValueChanged += _num_ValueChanged;
        // 
        // _lblAlpha
        // 
        _lblAlpha.Location = new Point(12, 99);
        _lblAlpha.Margin = new Padding(4, 0, 4, 0);
        _lblAlpha.Name = "_lblAlpha";
        _lblAlpha.Size = new Size(120, 20);
        _lblAlpha.TabIndex = 3;
        _lblAlpha.Text = "Кут удару α (°)";
        _lblAlpha.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _numAlpha
        // 
        _numAlpha.DecimalPlaces = 1;
        _numAlpha.Location = new Point(140, 96);
        _numAlpha.Margin = new Padding(4, 4, 4, 4);
        _numAlpha.Maximum = new decimal(new int[] { 85, 0, 0, 0 });
        _numAlpha.Minimum = new decimal(new int[] { 30, 0, 0, int.MinValue });
        _numAlpha.Name = "_numAlpha";
        _numAlpha.Size = new Size(100, 27);
        _numAlpha.TabIndex = 4;
        _numAlpha.TextAlign = HorizontalAlignment.Right;
        _numAlpha.Value = new decimal(new int[] { 30, 0, 0, 0 });
        _numAlpha.ValueChanged += _num_ValueChanged;
        // 
        // _lblH
        // 
        _lblH.Location = new Point(12, 167);
        _lblH.Margin = new Padding(4, 0, 4, 0);
        _lblH.Name = "_lblH";
        _lblH.Size = new Size(120, 20);
        _lblH.TabIndex = 6;
        _lblH.Text = "Висота h (м)";
        _lblH.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _numH
        // 
        _numH.DecimalPlaces = 2;
        _numH.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        _numH.Location = new Point(140, 164);
        _numH.Margin = new Padding(4, 4, 4, 4);
        _numH.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
        _numH.Name = "_numH";
        _numH.Size = new Size(100, 27);
        _numH.TabIndex = 7;
        _numH.TextAlign = HorizontalAlignment.Right;
        _numH.Value = new decimal(new int[] { 5, 0, 0, 65536 });
        _numH.ValueChanged += _num_ValueChanged;
        // 
        // _lblG
        // 
        _lblG.Location = new Point(12, 235);
        _lblG.Margin = new Padding(4, 0, 4, 0);
        _lblG.Name = "_lblG";
        _lblG.Size = new Size(120, 20);
        _lblG.TabIndex = 9;
        _lblG.Text = "g (м/с²)";
        _lblG.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _numG
        // 
        _numG.DecimalPlaces = 2;
        _numG.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
        _numG.Location = new Point(140, 232);
        _numG.Margin = new Padding(4, 4, 4, 4);
        _numG.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
        _numG.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        _numG.Name = "_numG";
        _numG.Size = new Size(100, 27);
        _numG.TabIndex = 10;
        _numG.TextAlign = HorizontalAlignment.Right;
        _numG.Value = new decimal(new int[] { 981, 0, 0, 131072 });
        _numG.ValueChanged += _num_ValueChanged;
        // 
        // _trkV0
        // 
        _trkV0.AutoSize = false;
        _trkV0.LargeChange = 5;
        _trkV0.Location = new Point(12, 60);
        _trkV0.Margin = new Padding(4, 4, 4, 4);
        _trkV0.Maximum = 60;
        _trkV0.Minimum = 1;
        _trkV0.Name = "_trkV0";
        _trkV0.Size = new Size(226, 32);
        _trkV0.TabIndex = 2;
        _trkV0.TickFrequency = 5;
        _trkV0.Value = 25;
        _trkV0.Scroll += _trk_Scroll;
        // 
        // _trkAlpha
        // 
        _trkAlpha.AutoSize = false;
        _trkAlpha.LargeChange = 5;
        _trkAlpha.Location = new Point(12, 128);
        _trkAlpha.Margin = new Padding(4, 4, 4, 4);
        _trkAlpha.Maximum = 85;
        _trkAlpha.Minimum = -30;
        _trkAlpha.Name = "_trkAlpha";
        _trkAlpha.Size = new Size(226, 32);
        _trkAlpha.TabIndex = 5;
        _trkAlpha.TickFrequency = 5;
        _trkAlpha.Value = 30;
        _trkAlpha.Scroll += _trk_Scroll;
        // 
        // _trkH
        // 
        _trkH.AutoSize = false;
        _trkH.LargeChange = 10;
        _trkH.Location = new Point(12, 196);
        _trkH.Margin = new Padding(4, 4, 4, 4);
        _trkH.Maximum = 100;
        _trkH.Minimum = 0;
        _trkH.Name = "_trkH";
        _trkH.Size = new Size(226, 32);
        _trkH.TabIndex = 8;
        _trkH.TickFrequency = 10;
        _trkH.Value = 5;
        _trkH.Scroll += _trk_Scroll;
        // 
        // _grpBall
        // 
        _grpBall.Controls.Add(_chkDrag);
        _grpBall.Controls.Add(_lblMass);
        _grpBall.Controls.Add(_numMass);
        _grpBall.Controls.Add(_lblRadius);
        _grpBall.Controls.Add(_numRadius);
        _grpBall.Controls.Add(_lblCd);
        _grpBall.Controls.Add(_numCd);
        _grpBall.Location = new Point(8, 288);
        _grpBall.Margin = new Padding(4, 4, 4, 4);
        _grpBall.Name = "_grpBall";
        _grpBall.Padding = new Padding(4, 4, 4, 4);
        _grpBall.Size = new Size(252, 164);
        _grpBall.TabIndex = 1;
        _grpBall.TabStop = false;
        _grpBall.Text = "М'яч і повітря";
        // 
        // _chkDrag
        // 
        _chkDrag.Location = new Point(12, 26);
        _chkDrag.Margin = new Padding(4, 4, 4, 4);
        _chkDrag.Name = "_chkDrag";
        _chkDrag.Size = new Size(228, 24);
        _chkDrag.TabIndex = 0;
        _chkDrag.Text = "Враховувати опір повітря";
        _chkDrag.UseVisualStyleBackColor = true;
        _chkDrag.CheckedChanged += _chkDrag_CheckedChanged;
        // 
        // _lblMass
        // 
        _lblMass.Location = new Point(12, 61);
        _lblMass.Margin = new Padding(4, 0, 4, 0);
        _lblMass.Name = "_lblMass";
        _lblMass.Size = new Size(120, 20);
        _lblMass.TabIndex = 1;
        _lblMass.Text = "Маса m (кг)";
        _lblMass.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _numMass
        // 
        _numMass.DecimalPlaces = 3;
        _numMass.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
        _numMass.Location = new Point(140, 58);
        _numMass.Margin = new Padding(4, 4, 4, 4);
        _numMass.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
        _numMass.Minimum = new decimal(new int[] { 5, 0, 0, 131072 });
        _numMass.Name = "_numMass";
        _numMass.Size = new Size(100, 27);
        _numMass.TabIndex = 2;
        _numMass.TextAlign = HorizontalAlignment.Right;
        _numMass.Value = new decimal(new int[] { 43, 0, 0, 131072 });
        _numMass.ValueChanged += _num_ValueChanged;
        // 
        // _lblRadius
        // 
        _lblRadius.Location = new Point(12, 95);
        _lblRadius.Margin = new Padding(4, 0, 4, 0);
        _lblRadius.Name = "_lblRadius";
        _lblRadius.Size = new Size(120, 20);
        _lblRadius.TabIndex = 3;
        _lblRadius.Text = "Радіус r (м)";
        _lblRadius.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _numRadius
        // 
        _numRadius.DecimalPlaces = 3;
        _numRadius.Increment = new decimal(new int[] { 5, 0, 0, 196608 });
        _numRadius.Location = new Point(140, 92);
        _numRadius.Margin = new Padding(4, 4, 4, 4);
        _numRadius.Maximum = new decimal(new int[] { 2, 0, 0, 65536 });
        _numRadius.Minimum = new decimal(new int[] { 5, 0, 0, 131072 });
        _numRadius.Name = "_numRadius";
        _numRadius.Size = new Size(100, 27);
        _numRadius.TabIndex = 4;
        _numRadius.TextAlign = HorizontalAlignment.Right;
        _numRadius.Value = new decimal(new int[] { 11, 0, 0, 131072 });
        _numRadius.ValueChanged += _num_ValueChanged;
        // 
        // _lblCd
        // 
        _lblCd.Location = new Point(12, 129);
        _lblCd.Margin = new Padding(4, 0, 4, 0);
        _lblCd.Name = "_lblCd";
        _lblCd.Size = new Size(120, 20);
        _lblCd.TabIndex = 5;
        _lblCd.Text = "Коеф. опору Cd";
        _lblCd.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // _numCd
        // 
        _numCd.DecimalPlaces = 2;
        _numCd.Increment = new decimal(new int[] { 1, 0, 0, 131072 });
        _numCd.Location = new Point(140, 126);
        _numCd.Margin = new Padding(4, 4, 4, 4);
        _numCd.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
        _numCd.Name = "_numCd";
        _numCd.Size = new Size(100, 27);
        _numCd.TabIndex = 6;
        _numCd.TextAlign = HorizontalAlignment.Right;
        _numCd.Value = new decimal(new int[] { 25, 0, 0, 131072 });
        _numCd.ValueChanged += _num_ValueChanged;
        // 
        // _grpActions
        // 
        _grpActions.Controls.Add(_btnCalc);
        _grpActions.Controls.Add(_btnAddCompare);
        _grpActions.Controls.Add(_btnClearCompare);
        _grpActions.Controls.Add(_btnExportChart);
        _grpActions.Controls.Add(_btnExportWindow);
        _grpActions.Location = new Point(8, 460);
        _grpActions.Margin = new Padding(4, 4, 4, 4);
        _grpActions.Name = "_grpActions";
        _grpActions.Padding = new Padding(4, 4, 4, 4);
        _grpActions.Size = new Size(252, 180);
        _grpActions.TabIndex = 2;
        _grpActions.TabStop = false;
        _grpActions.Text = "Дії";
        // 
        // _btnCalc
        // 
        _btnCalc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _btnCalc.Location = new Point(12, 26);
        _btnCalc.Margin = new Padding(4, 4, 4, 4);
        _btnCalc.Name = "_btnCalc";
        _btnCalc.Size = new Size(228, 32);
        _btnCalc.TabIndex = 0;
        _btnCalc.Text = "Обчислити";
        _btnCalc.UseVisualStyleBackColor = true;
        _btnCalc.Click += _btnCalc_Click;
        // 
        // _btnAddCompare
        // 
        _btnAddCompare.Location = new Point(12, 64);
        _btnAddCompare.Margin = new Padding(4, 4, 4, 4);
        _btnAddCompare.Name = "_btnAddCompare";
        _btnAddCompare.Size = new Size(112, 30);
        _btnAddCompare.TabIndex = 1;
        _btnAddCompare.Text = "До порівняння";
        _btnAddCompare.UseVisualStyleBackColor = true;
        _btnAddCompare.Click += _btnAddCompare_Click;
        // 
        // _btnClearCompare
        // 
        _btnClearCompare.Location = new Point(128, 64);
        _btnClearCompare.Margin = new Padding(4, 4, 4, 4);
        _btnClearCompare.Name = "_btnClearCompare";
        _btnClearCompare.Size = new Size(112, 30);
        _btnClearCompare.TabIndex = 2;
        _btnClearCompare.Text = "Очистити";
        _btnClearCompare.UseVisualStyleBackColor = true;
        _btnClearCompare.Click += _btnClearCompare_Click;
        // 
        // _btnExportChart
        // 
        _btnExportChart.Location = new Point(12, 100);
        _btnExportChart.Margin = new Padding(4, 4, 4, 4);
        _btnExportChart.Name = "_btnExportChart";
        _btnExportChart.Size = new Size(228, 30);
        _btnExportChart.TabIndex = 3;
        _btnExportChart.Text = "Зберегти графік у PNG";
        _btnExportChart.UseVisualStyleBackColor = true;
        _btnExportChart.Click += _btnExportChart_Click;
        // 
        // _btnExportWindow
        // 
        _btnExportWindow.Location = new Point(12, 136);
        _btnExportWindow.Margin = new Padding(4, 4, 4, 4);
        _btnExportWindow.Name = "_btnExportWindow";
        _btnExportWindow.Size = new Size(228, 30);
        _btnExportWindow.TabIndex = 4;
        _btnExportWindow.Text = "Зберегти вікно у PNG";
        _btnExportWindow.UseVisualStyleBackColor = true;
        _btnExportWindow.Click += _btnExportWindow_Click;
        // 
        // _pnlRight
        // 
        _pnlRight.Controls.Add(_grpResults);
        _pnlRight.Dock = DockStyle.Right;
        _pnlRight.Location = new Point(910, 0);
        _pnlRight.Margin = new Padding(4, 4, 4, 4);
        _pnlRight.Name = "_pnlRight";
        _pnlRight.Padding = new Padding(8, 8, 8, 8);
        _pnlRight.Size = new Size(270, 720);
        _pnlRight.TabIndex = 2;
        // 
        // _grpResults
        // 
        _grpResults.Controls.Add(_lblResults);
        _grpResults.Dock = DockStyle.Top;
        _grpResults.Location = new Point(8, 8);
        _grpResults.Margin = new Padding(4, 4, 4, 4);
        _grpResults.Name = "_grpResults";
        _grpResults.Padding = new Padding(8, 8, 8, 8);
        _grpResults.Size = new Size(254, 370);
        _grpResults.TabIndex = 0;
        _grpResults.TabStop = false;
        _grpResults.Text = "Результати";
        // 
        // _lblResults
        // 
        _lblResults.Dock = DockStyle.Fill;
        _lblResults.Font = new Font("Consolas", 9.5F);
        _lblResults.Location = new Point(8, 28);
        _lblResults.Margin = new Padding(4, 0, 4, 0);
        _lblResults.Name = "_lblResults";
        _lblResults.Size = new Size(238, 334);
        _lblResults.TabIndex = 0;
        _lblResults.Text = "—";
        // 
        // _chartTraj
        // 
        chartArea1.AxisX.LabelStyle.Format = "F1";
        chartArea1.AxisX.MajorGrid.LineColor = Color.Gainsboro;
        chartArea1.AxisX.Minimum = 0D;
        chartArea1.AxisX.Title = "Відстань x (м)";
        chartArea1.AxisX.TitleFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        chartArea1.AxisY.LabelStyle.Format = "F1";
        chartArea1.AxisY.MajorGrid.LineColor = Color.Gainsboro;
        chartArea1.AxisY.Title = "Висота y (м)";
        chartArea1.AxisY.TitleFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        chartArea1.BackColor = Color.FromArgb(250, 252, 255);
        chartArea1.Name = "Main";
        _chartTraj.ChartAreas.Add(chartArea1);
        _chartTraj.Dock = DockStyle.Fill;
        legend1.Alignment = StringAlignment.Center;
        legend1.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Bottom;
        legend1.Name = "Legend1";
        _chartTraj.Legends.Add(legend1);
        _chartTraj.Location = new Point(275, 0);
        _chartTraj.Margin = new Padding(4, 4, 4, 4);
        _chartTraj.Name = "_chartTraj";
        series1.ChartArea = "Main";
        series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
        series1.Color = Color.SaddleBrown;
        series1.IsVisibleInLegend = false;
        series1.Legend = "Legend1";
        series1.BorderWidth = 2;
        series1.Name = "Ground";
        _chartTraj.Series.Add(series1);
        series2.ChartArea = "Main";
        series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
        series2.Color = Color.FromArgb(0, 102, 204);
        series2.Legend = "Legend1";
        series2.LegendText = "Траєкторія м'яча";
        series2.BorderWidth = 3;
        series2.Name = "Trajectory";
        _chartTraj.Series.Add(series2);
        series3.ChartArea = "Main";
        series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Point;
        series3.Color = Color.Black;
        series3.Legend = "Legend1";
        series3.LegendText = "Точка удару";
        series3.MarkerSize = 9;
        series3.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
        series3.Name = "Start";
        _chartTraj.Series.Add(series3);
        series4.ChartArea = "Main";
        series4.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Point;
        series4.Color = Color.ForestGreen;
        series4.Legend = "Legend1";
        series4.LegendText = "Вершина";
        series4.MarkerSize = 11;
        series4.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Triangle;
        series4.Name = "Apex";
        _chartTraj.Series.Add(series4);
        series5.ChartArea = "Main";
        series5.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Point;
        series5.Color = Color.Crimson;
        series5.Legend = "Legend1";
        series5.LegendText = "Падіння";
        series5.MarkerSize = 12;
        series5.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Cross;
        series5.Name = "Landing";
        _chartTraj.Series.Add(series5);
        series6.ChartArea = "Main";
        series6.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Point;
        series6.Color = Color.Orange;
        series6.IsVisibleInLegend = false;
        series6.Legend = "Legend1";
        series6.MarkerBorderColor = Color.Black;
        series6.MarkerBorderWidth = 2;
        series6.MarkerSize = 16;
        series6.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
        series6.Name = "Ball";
        _chartTraj.Series.Add(series6);
        _chartTraj.Size = new Size(635, 484);
        _chartTraj.TabIndex = 1;
        title1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        title1.Name = "Title1";
        title1.Text = "Траєкторія польоту м'яча після удару футболіста";
        _chartTraj.Titles.Add(title1);
        // 
        // _pnlAnim
        // 
        _pnlAnim.Controls.Add(_btnPlay);
        _pnlAnim.Controls.Add(_btnStopAnim);
        _pnlAnim.Controls.Add(_trkTime);
        _pnlAnim.Controls.Add(_cmbSpeed);
        _pnlAnim.Controls.Add(_lblTime);
        _pnlAnim.Dock = DockStyle.Bottom;
        _pnlAnim.Location = new Point(275, 644);
        _pnlAnim.Margin = new Padding(4, 4, 4, 4);
        _pnlAnim.Name = "_pnlAnim";
        _pnlAnim.Size = new Size(635, 76);
        _pnlAnim.TabIndex = 4;
        // 
        // _btnPlay
        // 
        _btnPlay.Location = new Point(8, 8);
        _btnPlay.Margin = new Padding(4, 4, 4, 4);
        _btnPlay.Name = "_btnPlay";
        _btnPlay.Size = new Size(105, 32);
        _btnPlay.TabIndex = 0;
        _btnPlay.Text = "▶ Політ";
        _btnPlay.UseVisualStyleBackColor = true;
        _btnPlay.Click += _btnPlay_Click;
        // 
        // _btnStopAnim
        // 
        _btnStopAnim.Location = new Point(118, 8);
        _btnStopAnim.Margin = new Padding(4, 4, 4, 4);
        _btnStopAnim.Name = "_btnStopAnim";
        _btnStopAnim.Size = new Size(105, 32);
        _btnStopAnim.TabIndex = 1;
        _btnStopAnim.Text = "■ Стоп";
        _btnStopAnim.UseVisualStyleBackColor = true;
        _btnStopAnim.Click += _btnStopAnim_Click;
        // 
        // _trkTime
        // 
        _trkTime.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _trkTime.AutoSize = false;
        _trkTime.LargeChange = 50;
        _trkTime.Location = new Point(230, 8);
        _trkTime.Margin = new Padding(4, 4, 4, 4);
        _trkTime.Maximum = 1000;
        _trkTime.Name = "_trkTime";
        _trkTime.Size = new Size(300, 32);
        _trkTime.SmallChange = 5;
        _trkTime.TabIndex = 2;
        _trkTime.TickFrequency = 100;
        _trkTime.Scroll += _trkTime_Scroll;
        // 
        // _cmbSpeed
        // 
        _cmbSpeed.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _cmbSpeed.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbSpeed.Items.AddRange(new object[] { "0.1× (дуже повільно)", "0.25×", "0.5×", "1× (реальний час)", "2×", "4×" });
        _cmbSpeed.Location = new Point(538, 10);
        _cmbSpeed.Margin = new Padding(4, 4, 4, 4);
        _cmbSpeed.Name = "_cmbSpeed";
        _cmbSpeed.Size = new Size(90, 28);
        _cmbSpeed.TabIndex = 3;
        _cmbSpeed.SelectedIndexChanged += _cmbSpeed_SelectedIndexChanged;
        // 
        // _lblTime
        // 
        _lblTime.Location = new Point(8, 46);
        _lblTime.Margin = new Padding(4, 0, 4, 0);
        _lblTime.Name = "_lblTime";
        _lblTime.Size = new Size(520, 24);
        _lblTime.TabIndex = 4;
        _lblTime.Text = "t = 0.00 с";
        _lblTime.TextAlign = ContentAlignment.MiddleLeft;
        _lblTime.Font = new Font("Consolas", 10F);
        // 
        // _dgvCompare
        // 
        _dgvCompare.AllowUserToAddRows = false;
        _dgvCompare.AllowUserToDeleteRows = false;
        _dgvCompare.AllowUserToResizeRows = false;
        _dgvCompare.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgvCompare.BackgroundColor = SystemColors.Window;
        _dgvCompare.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        _dgvCompare.Columns.AddRange(new DataGridViewColumn[] { _colShow, _colNum, _colV0, _colAlpha, _colH, _colDrag, _colL, _colHmax, _colT });
        _dgvCompare.Dock = DockStyle.Bottom;
        _dgvCompare.Location = new Point(275, 484);
        _dgvCompare.Margin = new Padding(4, 4, 4, 4);
        _dgvCompare.MultiSelect = false;
        _dgvCompare.Name = "_dgvCompare";
        _dgvCompare.RowHeadersVisible = false;
        _dgvCompare.RowHeadersWidth = 51;
        _dgvCompare.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgvCompare.Size = new Size(635, 160);
        _dgvCompare.TabIndex = 3;
        _dgvCompare.CellValueChanged += _dgvCompare_CellValueChanged;
        _dgvCompare.CurrentCellDirtyStateChanged += _dgvCompare_CurrentCellDirtyStateChanged;
        // 
        // _colShow
        // 
        _colShow.FillWeight = 45F;
        _colShow.HeaderText = "Показ";
        _colShow.MinimumWidth = 6;
        _colShow.Name = "_colShow";
        _colShow.ReadOnly = false;
        _colShow.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // _colNum
        // 
        _colNum.FillWeight = 35F;
        _colNum.HeaderText = "№";
        _colNum.MinimumWidth = 6;
        _colNum.Name = "_colNum";
        _colNum.ReadOnly = true;
        _colNum.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // _colV0
        // 
        _colV0.FillWeight = 60F;
        _colV0.HeaderText = "v₀, м/с";
        _colV0.MinimumWidth = 6;
        _colV0.Name = "_colV0";
        _colV0.ReadOnly = true;
        _colV0.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // _colAlpha
        // 
        _colAlpha.FillWeight = 50F;
        _colAlpha.HeaderText = "α, °";
        _colAlpha.MinimumWidth = 6;
        _colAlpha.Name = "_colAlpha";
        _colAlpha.ReadOnly = true;
        _colAlpha.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // _colH
        // 
        _colH.FillWeight = 50F;
        _colH.HeaderText = "h, м";
        _colH.MinimumWidth = 6;
        _colH.Name = "_colH";
        _colH.ReadOnly = true;
        _colH.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // _colDrag
        // 
        _colDrag.FillWeight = 50F;
        _colDrag.HeaderText = "Опір";
        _colDrag.MinimumWidth = 6;
        _colDrag.Name = "_colDrag";
        _colDrag.ReadOnly = true;
        _colDrag.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // _colL
        // 
        _colL.FillWeight = 60F;
        _colL.HeaderText = "L, м";
        _colL.MinimumWidth = 6;
        _colL.Name = "_colL";
        _colL.ReadOnly = true;
        _colL.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // _colHmax
        // 
        _colHmax.FillWeight = 60F;
        _colHmax.HeaderText = "H, м";
        _colHmax.MinimumWidth = 6;
        _colHmax.Name = "_colHmax";
        _colHmax.ReadOnly = true;
        _colHmax.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // _colT
        // 
        _colT.FillWeight = 60F;
        _colT.HeaderText = "T, с";
        _colT.MinimumWidth = 6;
        _colT.Name = "_colT";
        _colT.ReadOnly = true;
        _colT.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // BallForm
        // 
        AcceptButton = _btnCalc;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1180, 720);
        Controls.Add(_chartTraj);
        Controls.Add(_dgvCompare);
        Controls.Add(_pnlAnim);
        Controls.Add(_pnlRight);
        Controls.Add(_pnlLeft);
        Margin = new Padding(4, 4, 4, 4);
        MinimumSize = new Size(1100, 600);
        Name = "BallForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Варіант 11. Траєкторія польоту м'яча після удару футболіста";
        FormClosing += BallForm_FormClosing;
        Load += BallForm_Load;
        _pnlLeft.ResumeLayout(false);
        _grpParams.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_numV0).EndInit();
        ((System.ComponentModel.ISupportInitialize)_numAlpha).EndInit();
        ((System.ComponentModel.ISupportInitialize)_numH).EndInit();
        ((System.ComponentModel.ISupportInitialize)_numG).EndInit();
        ((System.ComponentModel.ISupportInitialize)_trkV0).EndInit();
        ((System.ComponentModel.ISupportInitialize)_trkAlpha).EndInit();
        ((System.ComponentModel.ISupportInitialize)_trkH).EndInit();
        _grpBall.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_numMass).EndInit();
        ((System.ComponentModel.ISupportInitialize)_numRadius).EndInit();
        ((System.ComponentModel.ISupportInitialize)_numCd).EndInit();
        _grpActions.ResumeLayout(false);
        _pnlRight.ResumeLayout(false);
        _grpResults.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_chartTraj).EndInit();
        _pnlAnim.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)_trkTime).EndInit();
        ((System.ComponentModel.ISupportInitialize)_dgvCompare).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.ToolTip _tips;
    private System.Windows.Forms.Timer _timerAnim;
    private System.Windows.Forms.Panel _pnlLeft;
    private System.Windows.Forms.GroupBox _grpParams;
    private System.Windows.Forms.Label _lblV0;
    private System.Windows.Forms.NumericUpDown _numV0;
    private System.Windows.Forms.Label _lblAlpha;
    private System.Windows.Forms.NumericUpDown _numAlpha;
    private System.Windows.Forms.Label _lblH;
    private System.Windows.Forms.NumericUpDown _numH;
    private System.Windows.Forms.Label _lblG;
    private System.Windows.Forms.NumericUpDown _numG;
    private System.Windows.Forms.TrackBar _trkV0;
    private System.Windows.Forms.TrackBar _trkAlpha;
    private System.Windows.Forms.TrackBar _trkH;
    private System.Windows.Forms.GroupBox _grpBall;
    private System.Windows.Forms.CheckBox _chkDrag;
    private System.Windows.Forms.Label _lblMass;
    private System.Windows.Forms.NumericUpDown _numMass;
    private System.Windows.Forms.Label _lblRadius;
    private System.Windows.Forms.NumericUpDown _numRadius;
    private System.Windows.Forms.Label _lblCd;
    private System.Windows.Forms.NumericUpDown _numCd;
    private System.Windows.Forms.GroupBox _grpActions;
    private System.Windows.Forms.Button _btnCalc;
    private System.Windows.Forms.Button _btnAddCompare;
    private System.Windows.Forms.Button _btnClearCompare;
    private System.Windows.Forms.Button _btnExportChart;
    private System.Windows.Forms.Button _btnExportWindow;
    private System.Windows.Forms.Panel _pnlRight;
    private System.Windows.Forms.GroupBox _grpResults;
    private System.Windows.Forms.Label _lblResults;
    private System.Windows.Forms.DataVisualization.Charting.Chart _chartTraj;
    private System.Windows.Forms.Panel _pnlAnim;
    private System.Windows.Forms.Button _btnPlay;
    private System.Windows.Forms.Button _btnStopAnim;
    private System.Windows.Forms.TrackBar _trkTime;
    private System.Windows.Forms.ComboBox _cmbSpeed;
    private System.Windows.Forms.Label _lblTime;
    private System.Windows.Forms.DataGridView _dgvCompare;
    private System.Windows.Forms.DataGridViewCheckBoxColumn _colShow;
    private System.Windows.Forms.DataGridViewTextBoxColumn _colNum;
    private System.Windows.Forms.DataGridViewTextBoxColumn _colV0;
    private System.Windows.Forms.DataGridViewTextBoxColumn _colAlpha;
    private System.Windows.Forms.DataGridViewTextBoxColumn _colH;
    private System.Windows.Forms.DataGridViewTextBoxColumn _colDrag;
    private System.Windows.Forms.DataGridViewTextBoxColumn _colL;
    private System.Windows.Forms.DataGridViewTextBoxColumn _colHmax;
    private System.Windows.Forms.DataGridViewTextBoxColumn _colT;
}
