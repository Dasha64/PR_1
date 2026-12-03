using System.Diagnostics;
using System.Text;
using System.Windows.Forms.DataVisualization.Charting;

namespace BallTrajectory_V11;

public partial class BallForm : Form
{
    #region Поля

    // константи моделі
    private const double AirDensity = 1.225;   // густина повітря, кг/м³
    private const double Dt = 0.001;           // крок інтегрування, с
    private const int MaxSteps = 500000;
    private const int MaxPlotPoints = 300;     // скільки точок віддаємо на графік
    private const int MaxCompare = 6;

    // результати моделювання: i-й елемент кожного масиву — i-й момент часу
    private double[] _t, _x, _y, _vx, _vy;
    private int _n;
    private int _apex;

    // підсумкові величини
    private double _flightTime, _distance, _maxHeight, _landSpeed, _landAngle;

    // вхідні дані (зчитуються в ReadInputs)
    private double _v0, _alpha, _h, _g, _mass, _radius, _cd;
    private bool _drag;

    // порівняння
    private readonly Color[] _cmpColors =
    {
        Color.FromArgb(213, 94, 0),
        Color.FromArgb(0, 158, 115),
        Color.FromArgb(204, 121, 167),
        Color.FromArgb(230, 159, 0),
        Color.FromArgb(86, 180, 233),
        Color.FromArgb(120, 94, 240)
    };
    private readonly List<double> _cmpDistances = new List<double>();
    private int _cmpCounter;

    // анімація
    private readonly Stopwatch _sw = new Stopwatch();
    private readonly double[] _speedFactors = { 0.1, 0.25, 0.5, 1.0, 2.0, 4.0 };
    private double _animTime;          // поточний момент польоту, с
    private double _speedMul = 1.0;    // множник швидкості перегляду
    private bool _playing;

    // прапорці
    private bool _loading = true;
    private bool _syncing;

    #endregion

    #region Конструктор і події форми

    public BallForm()
    {
        InitializeComponent();
    }

    private void BallForm_Load(object sender, EventArgs e)
    {
        try
        {
            _tips.SetToolTip(_numV0, "Швидкість м'яча одразу після удару.");
            _tips.SetToolTip(_numAlpha, "Кут між напрямком удару і горизонтом.");
            _tips.SetToolTip(_numH, "Висота м'яча над землею в момент удару.");
            _tips.SetToolTip(_numG, "Прискорення вільного падіння (Земля ≈ 9.81 м/с²).");
            _tips.SetToolTip(_chkDrag, "Опір повітря F = ½·ρ·Cd·S·v², S = π·r². Без опору траєкторія — парабола.");
            _tips.SetToolTip(_numMass, "Футбольний м'яч розміру 5 — 0.41…0.45 кг.");
            _tips.SetToolTip(_numRadius, "Футбольний м'яч розміру 5 — близько 0.11 м.");
            _tips.SetToolTip(_numCd, "Коефіцієнт лобового опору, для м'яча ≈ 0.2…0.3.");
            _tips.SetToolTip(_trkV0, "Перетягніть — траєкторія перебудується одразу.");
            _tips.SetToolTip(_trkAlpha, "Перетягніть — траєкторія перебудується одразу.");
            _tips.SetToolTip(_trkH, "Висота з кроком 0.1 м.");
            _tips.SetToolTip(_btnAddCompare, "Запам'ятати поточну траєкторію, щоб порівняти з наступними.");
            _tips.SetToolTip(_btnExportChart, "Зберегти графік траєкторії у файл PNG.");
            _tips.SetToolTip(_trkTime, "Перетягніть, щоб покроково переглянути політ м'яча.");
            _tips.SetToolTip(_cmbSpeed, "Швидкість перегляду анімації: сповільнена або пришвидшена.");
            _tips.SetToolTip(_btnExportWindow, "Зберегти знімок усього вікна (графік, результати, таблиця) у PNG.");
            _tips.SetToolTip(_dgvCompare, "Зніміть позначку «Показ», щоб сховати криву з графіка. Найбільша дальність — зеленим.");

            _chartTraj.ChartAreas["Main"].AxisY.Minimum = 0;
            _cmbSpeed.SelectedIndex = 3;   // 1× — реальний час
            UpdateDragControls();

            _loading = false;
            Recalculate();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BallForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        _timerAnim.Stop();
        _sw.Stop();
    }

    #endregion

    #region Введення параметрів

    private void _num_ValueChanged(object sender, EventArgs e)
    {
        if (_syncing) return;
        Recalculate();
    }

    private void _chkDrag_CheckedChanged(object sender, EventArgs e)
    {
        UpdateDragControls();
        Recalculate();
    }

    private void _btnCalc_Click(object sender, EventArgs e)
    {
        Recalculate();
    }

    private void UpdateDragControls()
    {
        // без опору повітря маса, радіус і Cd на траєкторію не впливають
        bool on = _chkDrag.Checked;
        _numMass.Enabled = on;
        _numRadius.Enabled = on;
        _numCd.Enabled = on;
    }

    private void _trk_Scroll(object sender, EventArgs e)
    {
        ApplyTrackBar((TrackBar)sender);
    }

    private void ApplyTrackBar(TrackBar trk)
    {
        try
        {
            // зміна NumericUpDown сама викличе _num_ValueChanged -> Recalculate
            if (trk == _trkV0)
                _numV0.Value = Math.Clamp((decimal)trk.Value, _numV0.Minimum, _numV0.Maximum);
            else if (trk == _trkAlpha)
                _numAlpha.Value = Math.Clamp((decimal)trk.Value, _numAlpha.Minimum, _numAlpha.Maximum);
            else if (trk == _trkH)
                _numH.Value = Math.Clamp(trk.Value / 10M, _numH.Minimum, _numH.Maximum);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SyncTrackBars()
    {
        // повзунки повторюють значення полів (наприклад, після введення з клавіатури)
        _syncing = true;
        try
        {
            _trkV0.Value = Math.Clamp((int)Math.Round(_numV0.Value), _trkV0.Minimum, _trkV0.Maximum);
            _trkAlpha.Value = Math.Clamp((int)Math.Round(_numAlpha.Value), _trkAlpha.Minimum, _trkAlpha.Maximum);
            _trkH.Value = Math.Clamp((int)Math.Round(_numH.Value * 10M), _trkH.Minimum, _trkH.Maximum);
        }
        finally
        {
            _syncing = false;
        }
    }

    #endregion

    #region Моделювання

    private void Recalculate()
    {
        if (_loading) return;
        try
        {
            SyncTrackBars();
            ReadInputs();

            string error = CheckInputs();
            if (error != null)
            {
                _lblResults.ForeColor = Color.Crimson;
                _lblResults.Text = "Помилка:\n" + error;
                return;
            }

            Simulate();
            DrawTrajectory();
            ShowResults();
            StopAnimation();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ReadInputs()
    {
        _v0 = (double)_numV0.Value;
        _alpha = (double)_numAlpha.Value;
        _h = (double)_numH.Value;
        _g = (double)_numG.Value;
        _mass = (double)_numMass.Value;
        _radius = (double)_numRadius.Value;
        _cd = (double)_numCd.Value;
        _drag = _chkDrag.Checked;
    }

    private string CheckInputs()
    {
        if (_v0 <= 0) return "швидкість має бути більшою за нуль.";
        if (_g <= 0) return "g має бути більшим за нуль.";
        if (_h < 0) return "висота не може бути від'ємною.";
        // з землі м'яч під кутом ≤ 0° нікуди не полетить
        if (_h == 0 && _alpha <= 0) return "з рівня землі кут удару має бути більшим за 0°.";
        if (_drag && _mass <= 0) return "маса має бути більшою за нуль.";
        return null;
    }

    private void Simulate()
    {
        double a = _alpha * Math.PI / 180.0;
        double area = Math.PI * _radius * _radius;
        double k = _drag ? 0.5 * AirDensity * _cd * area / _mass : 0.0;

        var lt = new List<double>();
        var lx = new List<double>();
        var ly = new List<double>();
        var lvx = new List<double>();
        var lvy = new List<double>();

        double t = 0, x = 0, y = _h;
        double vx = _v0 * Math.Cos(a), vy = _v0 * Math.Sin(a);
        lt.Add(t); lx.Add(x); ly.Add(y); lvx.Add(vx); lvy.Add(vy);

        for (int step = 0; step < MaxSteps; step++)
        {
            // метод середньої точки (Рунге — Кутта 2-го порядку):
            // a = (−k·v·vx, −g − k·v·vy)
            double v = Math.Sqrt(vx * vx + vy * vy);
            double ax = -k * v * vx;
            double ay = -_g - k * v * vy;

            double vxm = vx + ax * Dt / 2;
            double vym = vy + ay * Dt / 2;
            double vm = Math.Sqrt(vxm * vxm + vym * vym);
            double axm = -k * vm * vxm;
            double aym = -_g - k * vm * vym;

            double nx = x + vxm * Dt;
            double ny = y + vym * Dt;
            double nvx = vx + axm * Dt;
            double nvy = vy + aym * Dt;

            if (ny < 0)
            {
                // м'яч перетнув землю всередині кроку — знаходимо точку падіння інтерполяцією
                double f = y / (y - ny);
                lt.Add(t + f * Dt);
                lx.Add(x + f * (nx - x));
                ly.Add(0.0);
                lvx.Add(vx + f * (nvx - vx));
                lvy.Add(vy + f * (nvy - vy));
                break;
            }

            t += Dt; x = nx; y = ny; vx = nvx; vy = nvy;
            lt.Add(t); lx.Add(x); ly.Add(y); lvx.Add(vx); lvy.Add(vy);
        }

        _t = lt.ToArray();
        _x = lx.ToArray();
        _y = ly.ToArray();
        _vx = lvx.ToArray();
        _vy = lvy.ToArray();
        _n = _t.Length;

        _apex = 0;
        for (int i = 1; i < _n; i++)
            if (_y[i] > _y[_apex]) _apex = i;

        _flightTime = _t[_n - 1];
        _distance = _x[_n - 1];
        _maxHeight = _y[_apex];
        _landSpeed = Math.Sqrt(_vx[_n - 1] * _vx[_n - 1] + _vy[_n - 1] * _vy[_n - 1]);
        _landAngle = Math.Abs(Math.Atan2(_vy[_n - 1], _vx[_n - 1]) * 180.0 / Math.PI);
    }

    private List<int> PlotIndices()
    {
        // Повний масив має тисячі точок. MSChart на таких дрібних відрізках
        // падає (GDI+ не може побудувати лінію довжиною в частку пікселя),
        // тому на графік іде не більше MaxPlotPoints точок.
        int step = Math.Max(1, _n / MaxPlotPoints);
        var all = new List<int>();
        for (int i = 0; i < _n; i += step) all.Add(i);
        if (all[all.Count - 1] != _n - 1) all.Add(_n - 1);

        // прибираємо точки, які майже збігаються з попередньою
        double eps = Math.Max(_distance, 1.0) * 1e-6;
        var idx = new List<int>();
        foreach (int i in all)
        {
            if (idx.Count > 0)
            {
                int p = idx[idx.Count - 1];
                if (Math.Abs(_x[i] - _x[p]) < eps && Math.Abs(_y[i] - _y[p]) < eps) continue;
            }
            idx.Add(i);
        }
        return idx;
    }

    private void DrawTrajectory()
    {
        var traj = _chartTraj.Series["Trajectory"];
        traj.Points.Clear();
        foreach (int i in PlotIndices()) traj.Points.AddXY(_x[i], _y[i]);

        _chartTraj.Series["Start"].Points.Clear();
        _chartTraj.Series["Start"].Points.AddXY(0.0, _h);

        _chartTraj.Series["Apex"].Points.Clear();
        _chartTraj.Series["Apex"].Points.AddXY(_x[_apex], _y[_apex]);

        _chartTraj.Series["Landing"].Points.Clear();
        _chartTraj.Series["Landing"].Points.AddXY(_distance, 0.0);

        UpdateGround();
    }

    private void UpdateGround()
    {
        // земля тягнеться трохи далі за найдовшу з кривих
        double maxX = _distance;
        foreach (double d in _cmpDistances)
            if (d > maxX) maxX = d;

        var ground = _chartTraj.Series["Ground"];
        ground.Points.Clear();
        if (maxX > 0)
        {
            ground.Points.AddXY(0.0, 0.0);
            ground.Points.AddXY(maxX * 1.05, 0.0);
        }
    }

    private void ShowResults()
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Format("Час польоту   {0,9:F3} с", _flightTime));
        sb.AppendLine(string.Format("Дальність     {0,9:F2} м", _distance));
        sb.AppendLine(string.Format("Макс. висота  {0,9:F2} м", _maxHeight));
        sb.AppendLine(string.Format("Час підйому   {0,9:F3} с", _t[_apex]));
        sb.AppendLine(string.Format("v падіння     {0,9:F2} м/с", _landSpeed));
        sb.AppendLine(string.Format("Кут падіння   {0,9:F1}°", _landAngle));
        double e0 = _mass * _v0 * _v0 / 2 + _mass * _g * _h;
        double e1 = _mass * _landSpeed * _landSpeed / 2;
        sb.AppendLine(string.Format("E на старті   {0,9:F2} Дж", e0));
        sb.AppendLine(string.Format("E при падінні {0,9:F2} Дж", e1));
        sb.AppendLine(string.Format("Втрати E      {0,9:F1} %", e0 > 0 ? (e0 - e1) / e0 * 100 : 0));
        sb.AppendLine();

        if (!_drag)
        {
            // перевірка за формулами для ідеального випадку
            double a = _alpha * Math.PI / 180.0;
            double vy0 = _v0 * Math.Sin(a);
            double tf = (vy0 + Math.Sqrt(vy0 * vy0 + 2 * _g * _h)) / _g;
            double hmax = vy0 > 0 ? _h + vy0 * vy0 / (2 * _g) : _h;
            sb.AppendLine("Перевірка (формули):");
            sb.AppendLine(string.Format("  T = {0:F3} с", tf));
            sb.AppendLine(string.Format("  L = {0:F2} м", _v0 * Math.Cos(a) * tf));
            sb.AppendLine(string.Format("  H = {0:F2} м", hmax));
        }
        else
        {
            sb.AppendLine("Опір повітря увімкнено:");
            sb.AppendLine(string.Format("  k = {0:F5} 1/м", 0.5 * AirDensity * _cd * Math.PI * _radius * _radius / _mass));
            sb.AppendLine("  траєкторія несиметрична,");
            sb.AppendLine("  спуск крутіший за підйом.");
        }

        _lblResults.ForeColor = SystemColors.ControlText;
        _lblResults.Text = sb.ToString();
    }

    #endregion

    #region Порівняння

    private void _btnAddCompare_Click(object sender, EventArgs e)
    {
        AddComparison();
    }

    private void _btnClearCompare_Click(object sender, EventArgs e)
    {
        ClearComparison();
    }

    private void AddComparison()
    {
        try
        {
            if (_n == 0) return;
            if (_dgvCompare.Rows.Count >= MaxCompare)
            {
                MessageBox.Show("Можна порівнювати не більше " + MaxCompare + " траєкторій. Натисніть «Очистити».",
                    "Порівняння", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _cmpCounter++;
            Color color = _cmpColors[(_cmpCounter - 1) % _cmpColors.Length];

            var s = new Series("Cmp" + _cmpCounter);
            s.ChartArea = "Main";
            s.Legend = "Legend1";
            s.ChartType = SeriesChartType.Line;
            s.BorderWidth = 2;
            s.BorderDashStyle = ChartDashStyle.Dash;
            s.Color = color;
            s.LegendText = string.Format("№{0}: {1:F0} м/с, {2:F0}°, h={3:F1} м{4}",
                _cmpCounter, _v0, _alpha, _h, _drag ? ", з опором" : "");
            foreach (int i in PlotIndices()) s.Points.AddXY(_x[i], _y[i]);
            // вставляємо одразу після землі, щоб поточна траєкторія лишалась зверху
            _chartTraj.Series.Insert(1, s);

            int r = _dgvCompare.Rows.Add(true, _cmpCounter,
                _v0.ToString("F1"), _alpha.ToString("F1"), _h.ToString("F2"), _drag ? "так" : "ні",
                _distance.ToString("F2"), _maxHeight.ToString("F2"), _flightTime.ToString("F2"));
            DataGridViewRow row = _dgvCompare.Rows[r];
            row.Tag = s.Name;
            row.Cells["_colNum"].Style.BackColor = color;
            row.Cells["_colNum"].Style.ForeColor = Color.White;
            row.Cells["_colNum"].Style.SelectionBackColor = color;

            _cmpDistances.Add(_distance);
            HighlightBest();
            UpdateGround();
            _dgvCompare.ClearSelection();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void HighlightBest()
    {
        int best = -1;
        for (int i = 0; i < _cmpDistances.Count; i++)
            if (best < 0 || _cmpDistances[i] > _cmpDistances[best]) best = i;

        for (int i = 0; i < _dgvCompare.Rows.Count; i++)
            _dgvCompare.Rows[i].Cells["_colL"].Style.BackColor = i == best ? Color.FromArgb(200, 240, 200) : Color.Empty;
    }

    private void ClearComparison()
    {
        try
        {
            for (int i = _chartTraj.Series.Count - 1; i >= 0; i--)
                if (_chartTraj.Series[i].Name.StartsWith("Cmp")) _chartTraj.Series.RemoveAt(i);

            _dgvCompare.Rows.Clear();
            _cmpDistances.Clear();
            _cmpCounter = 0;
            UpdateGround();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void _dgvCompare_CurrentCellDirtyStateChanged(object sender, EventArgs e)
    {
        // щоб прапорець «Показ» спрацьовував одразу, а не після виходу з клітинки
        if (_dgvCompare.IsCurrentCellDirty) _dgvCompare.CommitEdit(DataGridViewDataErrorContexts.Commit);
    }

    private void _dgvCompare_CellValueChanged(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != 0) return;
        ToggleComparison(e.RowIndex);
    }

    private void ToggleComparison(int rowIndex)
    {
        try
        {
            DataGridViewRow row = _dgvCompare.Rows[rowIndex];
            string name = row.Tag as string;
            if (name == null || _chartTraj.Series.IndexOf(name) < 0) return;
            _chartTraj.Series[name].Enabled = Convert.ToBoolean(row.Cells[0].Value);
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex);
        }
    }

    #endregion

    #region Експорт у PNG

    private void _btnExportChart_Click(object sender, EventArgs e)
    {
        ExportChartPng();
    }

    private void _btnExportWindow_Click(object sender, EventArgs e)
    {
        ExportWindowPng();
    }

    private string AskPngPath(string prefix)
    {
        using (var dlg = new SaveFileDialog())
        {
            dlg.Title = "Зберегти у PNG";
            dlg.Filter = "Зображення PNG (*.png)|*.png";
            dlg.DefaultExt = "png";
            dlg.FileName = string.Format("{0}_{1:yyyyMMdd_HHmmss}.png", prefix, DateTime.Now);
            return dlg.ShowDialog(this) == DialogResult.OK ? dlg.FileName : null;
        }
    }

    private void ExportChartPng()
    {
        try
        {
            if (_n == 0) return;
            string path = AskPngPath("trajectory");
            if (path == null) return;

            _chartTraj.SaveImage(path, ChartImageFormat.Png);
            MessageBox.Show("Графік збережено:\n" + path, "Експорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ExportWindowPng()
    {
        try
        {
            string path = AskPngPath("window");
            if (path == null) return;

            // діалог щойно закрився — даємо формі перемалюватися перед знімком
            Refresh();
            using (var bmp = new Bitmap(Width, Height))
            {
                DrawToBitmap(bmp, new Rectangle(0, 0, Width, Height));
                bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
            }
            MessageBox.Show("Знімок вікна збережено:\n" + path, "Експорт", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    #endregion

    #region Анімація

    private void _btnPlay_Click(object sender, EventArgs e)
    {
        TogglePlay();
    }

    private void _btnStopAnim_Click(object sender, EventArgs e)
    {
        StopAnimation();
    }

    private void _timerAnim_Tick(object sender, EventArgs e)
    {
        AnimationStep();
    }

    private void _trkTime_Scroll(object sender, EventArgs e)
    {
        ScrubTo(_trkTime.Value);
    }

    private void _cmbSpeed_SelectedIndexChanged(object sender, EventArgs e)
    {
        int i = Math.Clamp(_cmbSpeed.SelectedIndex, 0, _speedFactors.Length - 1);
        _speedMul = _speedFactors[i];
    }

    private void TogglePlay()
    {
        if (_n == 0) return;
        if (_playing)
        {
            PauseAnimation();
            return;
        }
        // якщо м'яч уже впав — починаємо спочатку
        if (_animTime >= _flightTime) _animTime = 0;
        _playing = true;
        _btnPlay.Text = "❚❚ Пауза";
        _sw.Restart();
        _timerAnim.Start();
    }

    private void PauseAnimation()
    {
        _playing = false;
        _timerAnim.Stop();
        _sw.Stop();
        _btnPlay.Text = "▶ Політ";
    }

    private void StopAnimation()
    {
        PauseAnimation();
        _animTime = 0;
        ShowBallAt(0);
    }

    private void AnimationStep()
    {
        try
        {
            // скільки пройшло реального часу з минулого кадру, з урахуванням множника
            _animTime += _sw.Elapsed.TotalSeconds * _speedMul;
            _sw.Restart();

            if (_animTime >= _flightTime)
            {
                _animTime = _flightTime;
                PauseAnimation();
            }
            ShowBallAt(_animTime);
        }
        catch (Exception ex)
        {
            _timerAnim.Stop();
            Debug.WriteLine(ex);
        }
    }

    private void ScrubTo(int position)
    {
        if (_n == 0) return;
        // під час перетягування повзунка анімація стає на паузу
        if (_playing) PauseAnimation();
        _animTime = position / 1000.0 * _flightTime;
        ShowBallAt(_animTime);
    }

    private void ShowBallAt(double time)
    {
        var ball = _chartTraj.Series["Ball"];
        ball.Points.Clear();
        if (_n == 0)
        {
            _lblTime.Text = "t = 0.00 с";
            return;
        }

        // номер відліку, найближчого до заданого часу
        int i = Array.BinarySearch(_t, time);
        if (i < 0) i = Math.Min(~i, _n - 1);

        ball.Points.AddXY(_x[i], _y[i]);
        double v = Math.Sqrt(_vx[i] * _vx[i] + _vy[i] * _vy[i]);
        _lblTime.Text = string.Format("t = {0:F2} с   x = {1:F1} м   y = {2:F1} м   v = {3:F1} м/с", _t[i], _x[i], _y[i], v);
        _trkTime.Value = _flightTime > 0 ? Math.Clamp((int)Math.Round(time / _flightTime * 1000.0), 0, 1000) : 0;
    }

    #endregion
}
