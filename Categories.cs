using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Forms.Design;

namespace KakeiboApp
{
    // カテゴリーの一覧をまとめておく係
    // なぜ作ったか:(自分の言葉で)
    // 同じ一覧が３か所に分かれているので、名前がずれないようにまとめている係
    internal static class Categories
    {
        // 支出のカテゴリー(14個)
        public static readonly string[] ExpenseCategories = 
        { 
            "食費", 
            "生活用品費",
            "交際費",
            "交通費",
            "衣服費",
            "教養娯楽費",
            "医療費",
            "特別費",
            "通信費",
            "車両費",
            "住居費",
            "水道光熱費",
            "税金・社会保険料",
            "保険料"
        };

        // 収入のカテゴリー(3個)
 
        public static readonly string[] IncomeCategories =
        {
            "給料",
            "年金",
            "その他の収入"
        };

        // 全部のカテゴリー(ComboBox 用、支出のあとに収入)
        // なぜ ToArray() がいるのか
        // Concat が返すのは配列ではなく、「つなげた並び」(IEnumerable<string>) です。
        // 左側の型は string[] なので、そのままだと型が合わずにエラーになります。
        // ToArray() で配列に直すと、型がそろいます。
        // Contains の結果(true / false)を、そのまま return すれば大丈夫です。
        public static readonly string[] AllCategories = ExpenseCategories.Concat(IncomeCategories).ToArray();

        // 収入のカテゴリーかどうかを調べる(収入なら true)
        public static bool IsIncome(string category)
        {
            return IncomeCategories.Contains(category);
        }
    }
}
