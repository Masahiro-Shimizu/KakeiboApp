using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace KakeiboApp
{
    /*
     * なぜこのクラスを作ったか:
     * メイン画面からLoadFixedCostsを呼べなかったのはprivateだったからFixedCostForm の中からしか呼べなかった
     * 読み込む先が固定費の画面の箱だからデータが固定費の画面の箱に入ってしまうため
     * なので、ファイルの読み書きを1か所(係)にまとめて、両方の画面から使えるようにした
     * 
     * staticをつけると何が違うのか(FixedCostForm との違い):
     * newをせず、クラス名.メソッド名() で直接呼べる
    */
    internal static class FixedCostStorage
    {
        #region 定数
        /*なぜ private でいいのか(画面はファイル名を知らなくていい理由):
         * ファイル名を使っているのは、このクラスの中の Load() と Save() だけ。だから外から見えなくていい(private でいい)
         */
        // 保存ファイルの定数
        private static readonly string FixedCostsFileName = DataFolder.GetFilePath("kakeibofixedcostrecords.json");
        private static readonly string BrokenFixedCostsFileName = DataFolder.GetFilePath("kakeibofixedcostrecords_broken.json");
        #endregion

        /* 
         * void ではなく List<FixedCost> と書いてあるのはなぜか
         * voidは戻り値がない場合に使用。今回はListという戻り値がある
         * 
         * return が4か所あるのはなぜか、それぞれ何を返しているか
         * ファイルがないとき → 空の一覧
         * 読めたけど中身が null だったとき → 空の一覧
         * ちゃんと読めたとき → 読んだ一覧
         * ファイルが壊れていたとき → (避難させてメッセージを出してから)空の一覧
         * どんな場合でも必ず何かの一覧を返して終わるように、4か所必要
         * 
         * 呼んだ側(画面)が null チェックをしなくていいのはなぜか
         * ファイルがなくても壊れていても、必ず「空の一覧」か「読んだ一覧」を返すため
         * null チェックは、この係の中で済ませているため
         */
        // 固定費のファイルを読み込んで、一覧を返す
        public static List<FixedCost> Load()
        {
            // 読み込むファイルのパスにファイルがあるかチェックをする
            if (!File.Exists(FixedCostsFileName))
            {
                // 空の一覧を返す
                return new List<FixedCost>();
            }

            try
            {
                // エラーが起きるかもしれない処理
                // ファイルがあれば、ファイルの中身を読み込む
                string jsonString = File.ReadAllText(FixedCostsFileName);
                // FixedCostsの一覧に戻す
                var loadedFixedCosts = JsonSerializer.Deserialize<List<FixedCost>>(jsonString);

                // Nullチェックを行う
                if (loadedFixedCosts == null)
                {
                    return new List<FixedCost>();
                }
                // loadedFixedCosts が、「読み込んだ一覧」なのでそのまま返せばいい
                return loadedFixedCosts;
            }
            catch (JsonException)
            {
                File.Move(FixedCostsFileName, BrokenFixedCostsFileName, true);
                // メッセージを出す
                MessageBox.Show("固定費データが読み込めませんでした。征弘に連絡してください", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return new List<FixedCost>();
            }
        }

        /*
         * ( ) の中の IEnumerable<FixedCost> fixedCosts は何を受け取っているのか
         * 固定費(FixedCost)が並んだ一覧そのもの。
         * 固定費が並んだ一覧なら BindingList でも List でも何でも受け取れるようにするため。
         */
        // 受け取った固定費の一覧を、ファイルに保存する
        public static void Save(IEnumerable<FixedCost> fixedCosts)
        {
            // 固定費全体を文字に変換する
            string jsonString = JsonSerializer.Serialize(fixedCosts);
            // 文字をファイルに書き込む
            File.WriteAllText(FixedCostsFileName, jsonString);
        }
    }
}
