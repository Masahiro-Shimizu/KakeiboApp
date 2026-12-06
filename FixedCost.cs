using System;
using System.Collections.Generic;
using System.Text;

namespace KakeiboApp
{
    // 何を表す:家計簿に入れる前のひな形
    // 誰が使う?:FixedCostForm、FixedCostStorage(読み込み・保存で、List<FixedCost> として扱っている)、MainForm(ComboBox に並べて、選んだら入力欄に入れている)が使用している
    // どこに行く?:固定費の画面の一覧、保存ファイルに保存される。メイン画面のComboBoxに表示、メイン画面の入力欄にコピーされてRecordになる
    internal class FixedCost
    {
        // 固定費の名前
        public string Name { get; set; } = ""; // = ""; がないと文字そのものがないになってしまうnullになる
        // 固定費の種類(カテゴリー)
        public string Category { get; set; } = "";
        // 固定費の金額 何も入れなければ自動で 0 になる
        public int Amount { get; set; } // = ""; がないのは、①""は文字なので、数字の箱に入らない。②intはnullにならない。
        // 固定費の支払先
        public string Payee { get; set; } = "";
        // 固定費についてのメモ
        public string Memo { get; set; } = "";
    }
}
