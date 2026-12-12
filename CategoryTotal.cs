using System;
using System.Collections.Generic;
using System.Text;

namespace KakeiboApp
{
    // 何を表す:グラフ①の1行分(カテゴリー1つと、その月の合計金額)を表す
    // 誰が使う?:集計の係(SummaryCalculator)と集計画面(SummaryForm)
    // どこに行く?:グラフ①の棒と金額、一番下の合計の計算
    internal class CategoryTotal
    {
        // カテゴリー名
        public string Category { get; set; } = "";

        // その月の合計金額
        public int Amount { get; set; }
    }
}
