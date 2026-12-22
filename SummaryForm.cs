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

            this.records = records;
            this.currentMonth = new DateTime(month.Year, month.Month, 1);
            monthPicker.Value = currentMonth;
            // 表示を「選んだ年月の分」に更新するメソッド
            RefreshSummary();
        }

        private void prevMonthButton_Click(object sender, EventArgs e)
        {
            monthPicker.Value = monthPicker.Value.AddMonths(-1);
        }

        private void nextMonthButton_Click(object sender, EventArgs e)
        {
            monthPicker.Value = monthPicker.Value.AddMonths(1);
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

        private void RefreshSummary()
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

            // 5. 縦の目盛りにカテゴリー名を出す
            string[] labels = totals.Select(t => t.Category).ToArray();
            categoryPlot.Plot.Axes.Left.SetTicks(positions, labels);

            // 6. 日本語が出るようにフォントを合わせる
            categoryPlot.Plot.Font.Set("Yu Gothic UI");
            // 7. 描き直す
            categoryPlot.Refresh();
        }


    }
}
