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
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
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
    }
}
