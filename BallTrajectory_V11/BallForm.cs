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

    // результати моделювання: i-й елемент кожного масиву — i-й момент часу
    private double[] _t, _x, _y, _vx, _vy;
    private int _n;
    private int _apex;

    // підсумкові величини
    private double _flightTime, _distance, _maxHeight, _landSpeed, _landAngle;

    // вхідні дані (зчитуються в ReadInputs)
    private double _v0, _alpha, _h, _g, _mass, _radius, _cd;
    private bool _drag;

    // прапорці
    private bool _loading = true;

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
            _tips.SetToolTip(_btnExportChart, "Зберегти графік траєкторії у файл PNG.");

            _chartTraj.ChartAreas["Main"].AxisY.Minimum = 0;
            UpdateDragControls();

            _loading = false;
            Recalculate();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    #endregion

    #region Введення параметрів

    private void _num_ValueChanged(object sender, EventArgs e)
    {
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

    #endregion

    #region Моделювання

    private void Recalculate()
    {
        if (_loading) return;
        try
        {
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
        double maxX = _distance;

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

    #region Експорт у PNG

    private void _btnExportChart_Click(object sender, EventArgs e)
    {
        ExportChartPng();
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

    #endregion
}
