using ScottPlot.TickGenerators.TimeUnits;
using System;
using System.Collections.Generic;
using System.Text;

namespace KakeiboApp
{
    internal static class SummaryCalculator
    {
        // その月の支出の合計を、カテゴリーごとに出す
        
        public static List<CategoryTotal> GetCategoryTotals(IEnumerable<Record> records,DateTime month)
        {
            // 1. 受け取ったデータから、その月の支出だけに絞る
            var monthRecords = records.Where(r => r.Date.Year == month.Year && r.Date.Month == month.Month && !r.IsIncome);

            // 4で入れる結果のリストを事前準備
            var totals = new List<CategoryTotal>();

            // 2. 支出のカテゴリーの一覧(14個)を、1つずつ順番に回す
            foreach (var category in Categories.ExpenseCategories)
            {
                // 3. そのカテゴリーの金額を合計する
                int amount = monthRecords.Where(r => r.Category == category).Sum(r => r.Amount);

                // 4. CategoryTotal を作って、結果のリストに入れる
                var total = new CategoryTotal
                {
                    Category = category,
                    Amount = amount
                };
                totals.Add(total);
            }

            // 5. 14件そろったリストを返す
            return totals;
        }

        public static List<MonthlyTotal> GetMonthlyTotals(IEnumerable<Record> records, int year)
        {
            // その年の収入と支出の合計を、月ごとに出す
            // 1. 受け取ったデータから、その年の分だけに絞る
            var yearRecords = records.Where(r => r.Date.Year == year);
            // 2. 結果のリストを用意する
            var totals = new List<MonthlyTotal>();
            // 3. 1月〜12月を、1つずつ順番に回す
            for (int month = 1; month <= 12; month++)
            {
                // 4. その月の収入の合計と、支出の合計を出す
                //int yearAmount = monthRecords.Where(r => r.IsIncome).Sum(r => r.Amount && r.Date.Month == month);
                //int yearExpense = monthRecords.Where(r => !r.IsIncome).Sum(r => r.Amount && r.Date.Month == month);
                int income = yearRecords.Where(r => r.IsIncome && r.Date.Month == month).Sum(r => r.Amount);
                int expense = yearRecords.Where(r => !r.IsIncome && r.Date.Month == month).Sum(r => r.Amount);
                // 5. MonthlyTotal を作って、結果のリストに入れる
                var total = new MonthlyTotal
                {
                    Month = month,
                    Income = income,
                    Expense = expense
                };
                totals.Add(total);
            }

            // 6. 12件そろったリストを返す
            return totals;
        }
    }
}
