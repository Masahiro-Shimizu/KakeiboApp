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
    }
}
