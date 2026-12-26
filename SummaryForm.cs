using ScottPlot.Colormaps;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;

namespace KakeiboApp
{
    internal partial class SummaryForm : Form
    {
        // フィールド
        // 受け取った全部のデータ(records)
        private readonly IEnumerable<Record> records;
        // 見ている月(currentMonth、日は1日にそろえる)
        private DateTime currentMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        // コンストラクタ:全部のデータと、メイン画面で見ていた月を受け取る
        // 1. 受け取ったものをフィールドに入れる
        // 2. monthPicker に受け取った月を入れる
        public SummaryForm(IEnumerable<Record> records, DateTime month)
        {
            InitializeComponent();
            // Windows の拡大/縮小に合わせて、グラフの文字や線も大きくする
            categoryPlot.Plot.ScaleFactor = categoryPlot.DeviceDpi / 96.0;
            // グラフをマウスで拡大・縮小・移動できないようにする
            categoryPlot.UserInputProcessor.Disable();

            yearPlot.Plot.ScaleFactor = yearPlot.DeviceDpi / 96.0;
            yearPlot.UserInputProcessor.Disable();

            this.records = records;
            this.currentMonth = new DateTime(month.Year, month.Month, 1);
            monthPicker.Value = currentMonth;
            // 表示を「選んだ年月の分」に更新するメソッド
            RefreshSummary();
        }

        private void prevMonthButton_Click(object sender, EventArgs e)
        {
            // 年別タブを見ているときは1年、月別タブのときは1か月戻す
            if (summaryTabControl.SelectedTab == yearTabPage)
            {
                monthPicker.Value = monthPicker.Value.AddYears(-1);
            }
            else
            {
                monthPicker.Value = monthPicker.Value.AddMonths(-1);
            }
        }

        private void nextMonthButton_Click(object sender, EventArgs e)
        {
            // 年別タブを見ているときは1年、月別タブのときは1か月進める
            if (summaryTabControl.SelectedTab == yearTabPage)
            {
                monthPicker.Value = monthPicker.Value.AddYears(1);
            }
            else
            {
                monthPicker.Value = monthPicker.Value.AddMonths(1);
            }
        }

        private void summaryCloseButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void monthPicker_ValueChanged(object sender, EventArgs e)
        {
            // ピッカーで選ばれた年月を currentMonth に入れる(1日にそろえる)→ RefreshDisplay → 合計も更新
            currentMonth = new DateTime(monthPicker.Value.Year, monthPicker.Value.Month, 1);

            // 表示を「選んだ年月の分」に更新するメソッド
            RefreshSummary();
        }

        private void DrawCategoryChart()
        {
            // グラフ①:その月の支出をカテゴリー別の横棒で出す
            // 1. グラフを空にする(前の月の棒が残らないように)
            categoryPlot.Plot.Clear();
            // 2. その月のカテゴリー別の合計をもらう(GetCategoryTotals)
            var totals = SummaryCalculator.GetCategoryTotals(records, currentMonth);
            // 3. 金額を double の配列にする(ScottPlot は double で受け取る)
            double[] values = totals.Select(t => (double)t.Amount).ToArray();
            // 4. の前に:棒を置く高さを決める(食費を一番上にする)
            double[] positions = Enumerable.Range(0, totals.Count)
                .Select(i => (double)(totals.Count - 1 - i))
                .ToArray();
            // 4. 横棒グラフを足す(高さと金額の両方を渡す)
            var bars = categoryPlot.Plot.Add.Bars(positions, values);
            bars.Horizontal = true;

            // 4-2. 棒の先に金額を出す
            foreach (var bar in bars.Bars)
            {
                bar.Label = bar.Value.ToString("N0") + "円";
            }
            bars.ValueLabelStyle.FontSize = 20;

            // 5. 縦の目盛りにカテゴリー名を出す
            string[] labels = totals.Select(t => t.Category).ToArray();
            categoryPlot.Plot.Axes.Left.SetTicks(positions, labels);

            // 6. 日本語が出るようにフォントを合わせる
            categoryPlot.Plot.Font.Set("Yu Gothic UI");
            // 横の目盛りを0からにする(一番長い棒の金額が切れないように、右に余白をとる)
            double maxValue = values.Max();
            if (maxValue == 0)
            {
                maxValue = 1000;   // 記録がない月は、0〜1,000円の目盛りにする
            }
            categoryPlot.Plot.Axes.SetLimitsX(0, maxValue * 1.15);

            //読みやすいように、文字を大きくする
            categoryPlot.Plot.Axes.Left.TickLabelStyle.FontSize = 20;     // カテゴリー名
            categoryPlot.Plot.Axes.Bottom.TickLabelStyle.FontSize = 14;   // 下の金額の目盛り
            // 合計を出す
            int total = totals.Sum(t => t.Amount);
            monthTotalLabel.Text = $"支出の合計 {total:N0}円";
            // 7. 描き直す
            categoryPlot.Refresh();
        }

        private void DrawYearChart()
        {
            // グラフ②:その年の収入と支出を月ごとに並べる
            // 1. グラフを空にする
            yearPlot.Plot.Clear();

            // 2. その年の月ごとの合計をもらう
            var totals = SummaryCalculator.GetMonthlyTotals(records, currentMonth.Year);

            // 3. 収入と支出の金額を、それぞれ double の配列にする
            double[] incomes = totals.Select(t => (double)t.Income).ToArray();
            double[] expenses = totals.Select(t => (double)t.Expense).ToArray();

            // 4. 棒を置く位置を決める(月の少し左に収入、少し右に支出)
            double[] incomePositions = totals.Select(t => t.Month - 0.2).ToArray();
            double[] expensePositions = totals.Select(t => t.Month + 0.2).ToArray();

            // 5. 収入と支出の棒を足す(細くして、名前をつける)
            var incomeBars = yearPlot.Plot.Add.Bars(incomePositions, incomes);
            var expenseBars = yearPlot.Plot.Add.Bars(expensePositions, expenses);
            foreach (var bar in incomeBars.Bars) bar.Size = 0.4;
            foreach (var bar in expenseBars.Bars) bar.Size = 0.4;
            incomeBars.LegendText = "収入";
            expenseBars.LegendText = "支出";
            yearPlot.Plot.ShowLegend();

            // 6. 下の目盛りに「1月」〜「12月」を出す
            double[] monthPositions = totals.Select(t => (double)t.Month).ToArray();
            string[] monthLabels = totals.Select(t => t.Month + "月").ToArray();
            yearPlot.Plot.Axes.Bottom.SetTicks(monthPositions, monthLabels);

            // 7. 日本語フォント、縦の目盛りを0から(グラフ①と同じ形)
            yearPlot.Plot.Font.Set("Yu Gothic UI");
            // 縦の目盛りを0からにする(一番長い棒の金額が切れないように、上に余白をとる)
            double maxValue = Math.Max(incomes.Max(), expenses.Max());
            if (maxValue == 0)
            {
                maxValue = 1000;   // 記録がない月は、0〜1,000円の目盛りにする
            }
            yearPlot.Plot.Axes.SetLimitsY(0, maxValue * 1.15);

            //読みやすいように、文字を大きくする
            yearPlot.Plot.Axes.Left.TickLabelStyle.FontSize = 14;     // 金額の目盛り
            yearPlot.Plot.Axes.Bottom.TickLabelStyle.FontSize = 20;   // 月

            //年の合計を出すかどうかは後で決める
            //monthTotalLabel.Text = $"支出の合計 {total:N0}円";
            // 7. 描き直す
            yearPlot.Refresh();
        }

        private void RefreshSummary()
        {
            DrawCategoryChart();   // 今の中身をそのまま移す(グラフ①)
            DrawYearChart();       // 新しく作る(グラフ②)
        }

        private void summaryTabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 年別タブのときは「2026年」、月別タブのときは「2026年12月」と表示する
            if (summaryTabControl.SelectedTab == yearTabPage)
            {
                monthPicker.CustomFormat = "yyyy年";
            }
            else
            {
                monthPicker.CustomFormat = "yyyy年MM月";
            }
        }
    }
}
