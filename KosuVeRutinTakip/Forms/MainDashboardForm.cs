using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using KosuVeRutinTakip.Models;
using KosuVeRutinTakip.Services;

namespace KosuVeRutinTakip.Forms
{
    public partial class MainDashboardForm : Form
    {
        private readonly User _currentUser;
        private readonly WorkoutService _workoutService = new WorkoutService();
        private readonly DailyRoutineService _routineService = new DailyRoutineService();
        private readonly ActivityTypeService _activityService = new ActivityTypeService();

        private int _selectedWorkoutId = 0;
        private int _selectedRoutineId = 0;

        public bool IsLogout { get; private set; } = false;

        public MainDashboardForm(User user)
        {
            InitializeComponent();
            _currentUser = user;

            this.Resize += (s, e) => AdjustResponsiveLayouts();
            this.tabControl1.SelectedIndexChanged += (s, e) => AdjustResponsiveLayouts();
            this.tabPage3.Resize += (s, e) => AdjustChartPanels();
        }

        private void MainDashboardForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Hoş geldin, {_currentUser.FullName}";

            dtpStartTime.Value = DateTime.Today.AddHours(DateTime.Now.Hour).AddMinutes(DateTime.Now.Minute);
            dtpEndTime.Value = dtpStartTime.Value.AddMinutes(30);

            dtpSleepStart.Value = DateTime.Today.AddHours(23).AddMinutes(30);
            dtpSleepEnd.Value = DateTime.Today.AddHours(7);

            LoadActivityTypes();
            cmbChartRange.SelectedIndex = 0;
            RefreshAllData();
            AdjustResponsiveLayouts();
        }

        private void AdjustResponsiveLayouts()
        {
            if (tabControl1.SelectedTab == tabPage1)
            {
                dgvWorkouts.Width = Math.Max(300, tabPage1.ClientSize.Width - 30);
                dgvWorkouts.Height = Math.Max(150, tabPage1.ClientSize.Height - dgvWorkouts.Top - 15);
                grpFilter.Width = Math.Max(300, tabPage1.ClientSize.Width - 30);
            }
            else if (tabControl1.SelectedTab == tabPage2)
            {
                dgvRoutines.Width = Math.Max(300, tabPage2.ClientSize.Width - 30);
                dgvRoutines.Height = Math.Max(150, tabPage2.ClientSize.Height - dgvRoutines.Top - 15);
                FormatRoutineGridColumns();
            }
            else if (tabControl1.SelectedTab == tabPage3)
            {
                AdjustChartPanels();
            }
        }

        private void AdjustChartPanels()
        {
            int margin = 15;
            int topOffset = 48;
            int availableWidth = Math.Max(300, tabPage3.ClientSize.Width - (margin * 2));
            int availableHeight = Math.Max(200, tabPage3.ClientSize.Height - topOffset - margin);
            int halfHeight = (availableHeight - 12) / 2;

            pnlDistanceChart.Location = new Point(margin, topOffset);
            pnlDistanceChart.Size = new Size(availableWidth, halfHeight);

            pnlSleepChart.Location = new Point(margin, topOffset + halfHeight + 12);
            pnlSleepChart.Size = new Size(availableWidth, halfHeight);

            pnlDistanceChart.Invalidate();
            pnlSleepChart.Invalidate();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            IsLogout = true;
            this.Close();
        }

        private void WorkoutTime_ValueChanged(object sender, EventArgs e)
        {
            TimeSpan start = dtpStartTime.Value.TimeOfDay;
            TimeSpan end = dtpEndTime.Value.TimeOfDay;
            if (end < start) end = end.Add(TimeSpan.FromDays(1));

            int totalMinutes = (int)Math.Round((end - start).TotalMinutes);
            txtDuration.Text = totalMinutes.ToString();
        }

        private void SleepTime_ValueChanged(object sender, EventArgs e)
        {
            TimeSpan start = dtpSleepStart.Value.TimeOfDay;
            TimeSpan end = dtpSleepEnd.Value.TimeOfDay;
            if (end <= start) end = end.Add(TimeSpan.FromDays(1));

            int totalMinutes = (int)Math.Round((end - start).TotalMinutes);
            txtSleepHours.Text = totalMinutes.ToString();
        }

        private void LoadActivityTypes()
        {
            var types = _activityService.GetAll();
            cmbActivityType.DataSource = types;
            cmbActivityType.DisplayMember = "TypeName";
            cmbActivityType.ValueMember = "Id";

            var filterList = new List<ActivityType>
            {
                new ActivityType { Id = 0, TypeName = "Tüm Aktiviteler" }
            };
            filterList.AddRange(types);

            cmbFilterActivity.DataSource = filterList;
            cmbFilterActivity.DisplayMember = "TypeName";
            cmbFilterActivity.ValueMember = "Id";

            var chartFilterList = new List<ActivityType>
            {
                new ActivityType { Id = 0, TypeName = "Tüm Aktiviteler" }
            };
            chartFilterList.AddRange(types);

            cmbChartActivity.DataSource = chartFilterList;
            cmbChartActivity.DisplayMember = "TypeName";
            cmbChartActivity.ValueMember = "Id";
        }

        private void RefreshAllData()
        {
            BindWorkoutGrid(_workoutService.GetAllByUser(_currentUser.Id));

            var routines = _routineService.GetAllByUser(_currentUser.Id);
            dgvRoutines.DataSource = null;
            dgvRoutines.DataSource = routines.Select(r => new
            {
                r.Id,
                r.UserId,
                r.RoutineDate,
                SleepMinutes = (int)Math.Round(r.SleepHours * 60m),
                r.ColdShowerDone,
                r.MeditationDone,
                r.ReadingDone
            }).ToList();
            FormatRoutineGridColumns();

            decimal totalKm = _workoutService.GetTotalDistanceKm(_currentUser.Id);
            int totalMin = _workoutService.GetTotalDurationMinutes(_currentUser.Id);
            int totalKcal = _workoutService.GetTotalCalories(_currentUser.Id);
            int avgSleepMinutes = (int)Math.Round(_routineService.GetAverageSleepHours(_currentUser.Id) * 60m);

            lblStats.Text = $"Toplam Mesafe: {totalKm:0.##} km  |  Toplam Süre: {totalMin} dk  |  Tahmini Kalori: {totalKcal} kcal  |  Ortalama Uyku: {avgSleepMinutes} dk";

            UpdateChartSummary();
            AdjustResponsiveLayouts();
        }

        private void FormatRoutineGridColumns()
        {
            if (dgvRoutines.Columns.Count == 0) return;

            if (dgvRoutines.Columns["UserId"] != null) dgvRoutines.Columns["UserId"].Visible = false;

            if (dgvRoutines.Columns["Id"] != null)
            {
                dgvRoutines.Columns["Id"].HeaderText = "No";
                dgvRoutines.Columns["Id"].FillWeight = 45;
            }
            if (dgvRoutines.Columns["RoutineDate"] != null)
            {
                dgvRoutines.Columns["RoutineDate"].HeaderText = "Tarih";
                dgvRoutines.Columns["RoutineDate"].FillWeight = 95;
            }
            if (dgvRoutines.Columns["SleepMinutes"] != null)
            {
                dgvRoutines.Columns["SleepMinutes"].HeaderText = "Uyku (dk)";
                dgvRoutines.Columns["SleepMinutes"].FillWeight = 80;
            }
            if (dgvRoutines.Columns["ColdShowerDone"] != null)
            {
                dgvRoutines.Columns["ColdShowerDone"].HeaderText = "Soğuk Duş";
                dgvRoutines.Columns["ColdShowerDone"].FillWeight = 80;
            }
            if (dgvRoutines.Columns["MeditationDone"] != null)
            {
                dgvRoutines.Columns["MeditationDone"].HeaderText = "Meditasyon";
                dgvRoutines.Columns["MeditationDone"].FillWeight = 80;
            }
            if (dgvRoutines.Columns["ReadingDone"] != null)
            {
                dgvRoutines.Columns["ReadingDone"].HeaderText = "Kitap Okuma";
                dgvRoutines.Columns["ReadingDone"].FillWeight = 85;
            }

            dgvRoutines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void BindWorkoutGrid(List<Workout> workouts)
        {
            dgvWorkouts.DataSource = null;
            dgvWorkouts.DataSource = workouts;
            if (dgvWorkouts.Columns["UserId"] != null) dgvWorkouts.Columns["UserId"].Visible = false;
            if (dgvWorkouts.Columns["ActivityTypeId"] != null) dgvWorkouts.Columns["ActivityTypeId"].Visible = false;
            dgvWorkouts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            int? selectedTypeId = cmbFilterActivity.SelectedValue != null ? Convert.ToInt32(cmbFilterActivity.SelectedValue) : (int?)null;
            DateTime? start = dtpFilterStart.Checked ? dtpFilterStart.Value.Date : (DateTime?)null;
            DateTime? end = dtpFilterEnd.Checked ? dtpFilterEnd.Value.Date : (DateTime?)null;

            var filtered = _workoutService.FilterWorkouts(_currentUser.Id, selectedTypeId, start, end, txtFilterSearch.Text);
            BindWorkoutGrid(filtered);
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            cmbFilterActivity.SelectedIndex = 0;
            dtpFilterStart.Checked = false;
            dtpFilterEnd.Checked = false;
            txtFilterSearch.Clear();
            BindWorkoutGrid(_workoutService.GetAllByUser(_currentUser.Id));
        }

        private int GetSelectedDaysRange()
        {
            return cmbChartRange.SelectedIndex == 1 ? 30 : 7;
        }

        private int GetSelectedChartActivityId()
        {
            if (cmbChartActivity.SelectedValue is int id) return id;
            return 0;
        }

        private void cmbChartRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateChartSummary();
            pnlDistanceChart.Invalidate();
            pnlSleepChart.Invalidate();
        }

        private void cmbChartActivity_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateChartSummary();
            pnlDistanceChart.Invalidate();
        }

        private void UpdateChartSummary()
        {
            int days = GetSelectedDaysRange();
            int activityId = GetSelectedChartActivityId();
            DateTime startDate = DateTime.Today.AddDays(-(days - 1));

            var recentWorkouts = _workoutService.GetAllByUser(_currentUser.Id)
                .Where(w => w.WorkoutDate.Date >= startDate && w.WorkoutDate.Date <= DateTime.Today).ToList();

            if (activityId > 0)
            {
                recentWorkouts = recentWorkouts.Where(w => w.ActivityTypeId == activityId).ToList();
            }

            var recentRoutines = _routineService.GetAllByUser(_currentUser.Id)
                .Where(r => r.RoutineDate.Date >= startDate && r.RoutineDate.Date <= DateTime.Today).ToList();

            decimal periodKm = recentWorkouts.Sum(w => w.DistanceKm);
            int periodMin = recentWorkouts.Sum(w => w.DurationMinutes);
            int periodKcal = recentWorkouts.Sum(w => w.CalculateCalories());
            int periodAvgSleepMinutes = recentRoutines.Any() ? (int)Math.Round(recentRoutines.Average(r => r.SleepHours) * 60m) : 0;

            lblChartSummary.Text = $"Mesafe: {periodKm:0.##} km | Süre: {periodMin} dk | Kalori: {periodKcal} kcal | Ort. Uyku: {periodAvgSleepMinutes} dk";
        }

        private void pnlDistanceChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int days = GetSelectedDaysRange();
            int activityId = GetSelectedChartActivityId();
            string activityName = cmbChartActivity.Text;
            DateTime startDate = DateTime.Today.AddDays(-(days - 1));

            var workouts = _workoutService.GetAllByUser(_currentUser.Id);
            if (activityId > 0)
            {
                workouts = workouts.Where(w => w.ActivityTypeId == activityId).ToList();
            }

            // Seçilen aktivitede mesafe kaydı yoksa (ör. Meditasyon, Esneme & Mobilite) süreyi (dk) çiz
            bool useDurationChart = activityId > 0 && workouts.All(w => w.DistanceKm == 0);

            var dailyData = new List<(string Label, double Value)>();
            for (int i = 0; i < days; i++)
            {
                DateTime day = startDate.AddDays(i);
                var dayWorkouts = workouts.Where(w => w.WorkoutDate.Date == day);
                double val = useDurationChart
                    ? dayWorkouts.Sum(w => w.DurationMinutes)
                    : (double)dayWorkouts.Sum(w => w.DistanceKm);
                dailyData.Add((day.ToString("dd.MM"), val));
            }

            string chartTitle = useDurationChart
                ? $"{activityName} Süresi (dk) - Son {days} Gün"
                : $"{activityName} Mesafesi (km) - Son {days} Gün";

            double minAxis = useDurationChart ? 30.0 : 5.0;
            DrawBarChart(g, pnlDistanceChart.ClientRectangle, chartTitle, dailyData, Color.FromArgb(41, 128, 185), minAxis);
        }

        private void pnlSleepChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int days = GetSelectedDaysRange();
            DateTime startDate = DateTime.Today.AddDays(-(days - 1));
            var routines = _routineService.GetAllByUser(_currentUser.Id);

            var dailyData = new List<(string Label, double Value)>();
            for (int i = 0; i < days; i++)
            {
                DateTime day = startDate.AddDays(i);
                var dayRoutine = routines.FirstOrDefault(r => r.RoutineDate.Date == day);
                double sleepMinutes = dayRoutine != null ? Math.Round((double)dayRoutine.SleepHours * 60.0) : 0;
                dailyData.Add((day.ToString("dd.MM"), sleepMinutes));
            }

            DrawLineChart(g, pnlSleepChart.ClientRectangle, $"Günlük Uyku Süresi Takibi (dk) - Son {days} Gün", dailyData, Color.FromArgb(39, 174, 96));
        }

        private void DrawBarChart(Graphics g, Rectangle bounds, string title, List<(string Label, double Value)> data, Color barColor, double defaultMinAxis = 5.0)
        {
            using (Font titleFont = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (Font labelFont = new Font("Segoe UI", 7.5F))
            using (Pen gridPen = new Pen(Color.FromArgb(230, 230, 230), 1))
            using (Brush barBrush = new SolidBrush(barColor))
            {
                g.DrawString(title, titleFont, Brushes.Black, 12, 8);

                int leftPad = 48, rightPad = 24, topPad = 36, bottomPad = 28;
                int chartW = bounds.Width - leftPad - rightPad;
                int chartH = bounds.Height - topPad - bottomPad;
                if (chartW <= 20 || chartH <= 20) return;

                double maxVal = Math.Max(defaultMinAxis, data.Max(d => d.Value) * 1.2);

                for (int step = 0; step <= 4; step++)
                {
                    int y = topPad + chartH - (int)(chartH * (step / 4.0));
                    g.DrawLine(gridPen, leftPad, y, leftPad + chartW, y);
                    double axisVal = (maxVal * step) / 4.0;
                    g.DrawString(axisVal.ToString("0.#"), labelFont, Brushes.DimGray, 8, y - 7);
                }

                int count = data.Count;
                float slotWidth = (float)chartW / count;
                float barWidth = Math.Max(6f, slotWidth * 0.55f);
                int labelStep = count > 14 ? 3 : 1;

                for (int i = 0; i < count; i++)
                {
                    float xCenter = leftPad + (i * slotWidth) + (slotWidth / 2f);
                    float barHeight = (float)((data[i].Value / maxVal) * chartH);
                    float xBar = xCenter - (barWidth / 2f);
                    float yBar = topPad + chartH - barHeight;

                    if (barHeight > 0)
                    {
                        g.FillRectangle(barBrush, xBar, yBar, barWidth, barHeight);
                        if (count <= 14 || data[i].Value > 0)
                        {
                            string valStr = data[i].Value.ToString("0.#");
                            SizeF sz = g.MeasureString(valStr, labelFont);
                            g.DrawString(valStr, labelFont, Brushes.Black, xCenter - sz.Width / 2f, yBar - 14);
                        }
                    }

                    if (i % labelStep == 0 || i == count - 1)
                    {
                        SizeF lblSz = g.MeasureString(data[i].Label, labelFont);
                        g.DrawString(data[i].Label, labelFont, Brushes.DimGray, xCenter - lblSz.Width / 2f, topPad + chartH + 5);
                    }
                }
            }
        }

        private void DrawLineChart(Graphics g, Rectangle bounds, string title, List<(string Label, double Value)> data, Color lineColor)
        {
            using (Font titleFont = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (Font labelFont = new Font("Segoe UI", 7.5F))
            using (Pen gridPen = new Pen(Color.FromArgb(230, 230, 230), 1))
            using (Pen linePen = new Pen(lineColor, 2.5f))
            using (Brush pointBrush = new SolidBrush(lineColor))
            {
                g.DrawString(title, titleFont, Brushes.Black, 12, 8);

                int leftPad = 48, rightPad = 24, topPad = 36, bottomPad = 28;
                int chartW = bounds.Width - leftPad - rightPad;
                int chartH = bounds.Height - topPad - bottomPad;
                if (chartW <= 20 || chartH <= 20) return;

                double maxVal = Math.Max(600.0, data.Max(d => d.Value) * 1.15);

                for (int step = 0; step <= 4; step++)
                {
                    int y = topPad + chartH - (int)(chartH * (step / 4.0));
                    g.DrawLine(gridPen, leftPad, y, leftPad + chartW, y);
                    double axisVal = (maxVal * step) / 4.0;
                    g.DrawString(axisVal.ToString("0"), labelFont, Brushes.DimGray, 8, y - 7);
                }

                int count = data.Count;
                float slotWidth = (float)chartW / count;
                int labelStep = count > 14 ? 3 : 1;
                PointF[] points = new PointF[count];

                for (int i = 0; i < count; i++)
                {
                    float x = leftPad + (i * slotWidth) + (slotWidth / 2f);
                    float y = topPad + chartH - (float)((data[i].Value / maxVal) * chartH);
                    points[i] = new PointF(x, y);

                    if (i % labelStep == 0 || i == count - 1)
                    {
                        SizeF lblSz = g.MeasureString(data[i].Label, labelFont);
                        g.DrawString(data[i].Label, labelFont, Brushes.DimGray, x - lblSz.Width / 2f, topPad + chartH + 5);
                    }
                }

                if (points.Length > 1)
                {
                    g.DrawLines(linePen, points);
                }

                for (int i = 0; i < count; i++)
                {
                    g.FillEllipse(pointBrush, points[i].X - 3.5f, points[i].Y - 3.5f, 7f, 7f);
                    if (data[i].Value > 0 && (count <= 14 || i % 2 == 0 || i == count - 1))
                    {
                        string valStr = data[i].Value.ToString("0");
                        SizeF sz = g.MeasureString(valStr, labelFont);
                        g.DrawString(valStr, labelFont, Brushes.Black, points[i].X - sz.Width / 2f, points[i].Y - 16);
                    }
                }
            }
        }

        private void btnAddWorkout_Click(object sender, EventArgs e)
        {
            try
            {
                var workout = new Workout
                {
                    UserId = _currentUser.Id,
                    ActivityTypeId = Convert.ToInt32(cmbActivityType.SelectedValue),
                    WorkoutDate = dtpWorkoutDate.Value,
                    DistanceKm = decimal.TryParse(txtDistance.Text, out decimal km) ? km : 0,
                    DurationMinutes = int.TryParse(txtDuration.Text, out int dk) ? dk : 0,
                    Notes = txtNotes.Text.Trim()
                };

                _workoutService.Add(workout);
                MessageBox.Show("Antrenman kaydedildi.");
                RefreshAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUpdateWorkout_Click(object sender, EventArgs e)
        {
            if (_selectedWorkoutId == 0) { MessageBox.Show("Listeden güncellenecek satırı seçin."); return; }
            try
            {
                var workout = new Workout
                {
                    Id = _selectedWorkoutId,
                    UserId = _currentUser.Id,
                    ActivityTypeId = Convert.ToInt32(cmbActivityType.SelectedValue),
                    WorkoutDate = dtpWorkoutDate.Value,
                    DistanceKm = decimal.TryParse(txtDistance.Text, out decimal km) ? km : 0,
                    DurationMinutes = int.TryParse(txtDuration.Text, out int dk) ? dk : 0,
                    Notes = txtNotes.Text.Trim()
                };

                _workoutService.Update(workout);
                MessageBox.Show("Antrenman güncellendi.");
                RefreshAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDeleteWorkout_Click(object sender, EventArgs e)
        {
            if (_selectedWorkoutId == 0) { MessageBox.Show("Listeden silinecek satırı seçin."); return; }
            _workoutService.Delete(_selectedWorkoutId);
            _selectedWorkoutId = 0;
            MessageBox.Show("Antrenman silindi.");
            RefreshAllData();
        }

        private void dgvWorkouts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvWorkouts.Rows[e.RowIndex];
            _selectedWorkoutId = Convert.ToInt32(row.Cells["Id"].Value);
            cmbActivityType.SelectedValue = Convert.ToInt32(row.Cells["ActivityTypeId"].Value);
            dtpWorkoutDate.Value = Convert.ToDateTime(row.Cells["WorkoutDate"].Value);
            txtDistance.Text = row.Cells["DistanceKm"].Value.ToString();
            txtDuration.Text = row.Cells["DurationMinutes"].Value.ToString();
            txtNotes.Text = row.Cells["Notes"].Value?.ToString();
        }

        private void btnAddRoutine_Click(object sender, EventArgs e)
        {
            try
            {
                decimal sleepMinutes = decimal.TryParse(txtSleepHours.Text, out decimal sm) ? sm : 0;
                var routine = new DailyRoutine
                {
                    UserId = _currentUser.Id,
                    RoutineDate = dtpRoutineDate.Value,
                    SleepHours = Math.Round(sleepMinutes / 60m, 2),
                    ColdShowerDone = chkColdShower.Checked,
                    MeditationDone = chkMeditation.Checked,
                    ReadingDone = chkReading.Checked
                };

                _routineService.Add(routine);
                MessageBox.Show("Günlük rutin kaydedildi.");
                RefreshAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnUpdateRoutine_Click(object sender, EventArgs e)
        {
            if (_selectedRoutineId == 0) { MessageBox.Show("Listeden güncellenecek satırı seçin."); return; }
            try
            {
                decimal sleepMinutes = decimal.TryParse(txtSleepHours.Text, out decimal sm) ? sm : 0;
                var routine = new DailyRoutine
                {
                    Id = _selectedRoutineId,
                    UserId = _currentUser.Id,
                    RoutineDate = dtpRoutineDate.Value,
                    SleepHours = Math.Round(sleepMinutes / 60m, 2),
                    ColdShowerDone = chkColdShower.Checked,
                    MeditationDone = chkMeditation.Checked,
                    ReadingDone = chkReading.Checked
                };

                _routineService.Update(routine);
                MessageBox.Show("Günlük rutin güncellendi.");
                RefreshAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnDeleteRoutine_Click(object sender, EventArgs e)
        {
            if (_selectedRoutineId == 0) { MessageBox.Show("Listeden silinecek satırı seçin."); return; }
            _routineService.Delete(_selectedRoutineId);
            _selectedRoutineId = 0;
            MessageBox.Show("Günlük rutin silindi.");
            RefreshAllData();
        }

        private void dgvRoutines_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvRoutines.Rows[e.RowIndex];
            _selectedRoutineId = Convert.ToInt32(row.Cells["Id"].Value);
            dtpRoutineDate.Value = Convert.ToDateTime(row.Cells["RoutineDate"].Value);
            txtSleepHours.Text = row.Cells["SleepMinutes"].Value.ToString();
            chkColdShower.Checked = Convert.ToBoolean(row.Cells["ColdShowerDone"].Value);
            chkMeditation.Checked = Convert.ToBoolean(row.Cells["MeditationDone"].Value);
            chkReading.Checked = Convert.ToBoolean(row.Cells["ReadingDone"].Value);
        }
    }
}