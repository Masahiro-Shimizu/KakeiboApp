using System;
using System.Collections.Generic;
using System.Text;

namespace KakeiboApp
{
    // 何を表す:グラフ②の1か月分(その月の収入の合計と支出の合計)
    // 誰が使う?:集計の係(SummaryCalculator)が作って、集計画面(SummaryForm)が受け取る
    // どこに行く?:グラフ②の棒(月ごとに収入と支出の2本)

    internal class MonthlyTotal
    {
        // 月(1〜12)
        public int Month { get; set; }
        // その月の収入の合計
        public int Income { get; set; }
        // その月の支出の合計
        public int Expense { get; set; }
    }
}
