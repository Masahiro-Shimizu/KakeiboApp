using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace KakeiboApp
{
    /*
     * この画面は何をする画面：
     * 固定費を入力・表示・登録・削除する画面
     * 
     * 誰が開く？
     * メイン画面のボタンと、メニューの設定から開く
     */
    public partial class FixedCostForm : Form
    {
        #region フィールド
        /*
         * なぜListではなくBindingListを使っている？
         * メイン画面と同じく、普通のListだと、データを追加しても一覧が更新されないので、BindingListを使って画面に通知を出せるようにしている
         * 
         * MainForm の records と、ここの fixedCosts はどう違う?
         * MainForm の recordsは「家計簿の1件」、ここの fixedCostsは「固定費の1件」 。固定費は月で絞り込む必要はないので、1個でよい。
         */
        // 固定費の一覧の箱(フィールド)
        // Recordは家計簿の1件なのでFixedCost(固定費の1件)にする。
        private readonly BindingList<FixedCost> fixedCosts = new BindingList<FixedCost>();

        #endregion

        #region コンストラクタ
        // 中でやっている3つのことは何?それぞれなぜ必要?
        // 固定費の画面にデータを表示させる。固定費のデータを表示させるために必要
        // 列名を英語から日本語に変換している。使用者が見やすいようにするため。
        // 保存してあるデータをJSONファイルから読み込んでいる。記録したデータを読み込むのに必要
        public FixedCostForm()
        {
            InitializeComponent();

            // カテゴリーをCategories.csから入れる
            fixedCategoryComboBox.Items.AddRange(Categories.AllCategories);

            // この画面はこの固定費を映してね とつなぐ
            fixedCostsDataGridView.DataSource = fixedCosts;

            // 列名が英語のままなので日本語にする
            SetupColumns();

            // JSONファイルからデータを読み込む
            LoadFixedCosts();
        }
        #endregion

        #region イベントハンドラ

        /*
         * 名前のチェックで、== "" ではなく IsNullOrWhiteSpace を使っているのはなぜ?
         * nullもしくはスペースで登録ができないようにするために必要。== ""だとスペースは通ってしまう
         * 
         * チェックが3つあるけど、どれか1つでも引っかかったらどうなる?
         * メッセージが表示されて追加ができないようになっている
         */
        // 追加ボタン
        private void fixedAddButton_Click(object sender, EventArgs e)
        {
            // 名前の入力チェック
            if (string.IsNullOrWhiteSpace(fixedNameTextBox.Text))
            {
                MessageBox.Show("名前を入力してください。");
                return;
            }
            // カテゴリーの入力チェック
            if (fixedCategoryComboBox.SelectedIndex < 0)
            {
                MessageBox.Show("カテゴリを選択してください。");
                return;
            }

            // 文字を数値に変換出来たらtrue,できなかったらfalseで返す
            if (!int.TryParse(fixedAmountTextBox.Text, out int fixedAmount) || fixedAmount <= 0)
            {
                MessageBox.Show("金額は1以上の数値を入力してください。");
                return;
            }

            // FixedCostを作って一覧に追加
            var fixedCost = new FixedCost
            {
                Name = fixedNameTextBox.Text,
                Category = fixedCategoryComboBox.Text,
                Amount = fixedAmount,
                Payee = payeeTextBox.Text,
                Memo = fixedMemoTextBox.Text
            };
            fixedCosts.Add(fixedCost);

            // 入力欄をクリア
            ClearInputs();
            // 追加したらすぐに保存する
            SaveFixedCosts();
            // ガイドラベルを更新する
            this.guideLabel.Text = "追加しました。";
        }

        // Close() したあと、MainForm 側ではどの行から処理が続く?
        // FixedCostRead();から処理が続く。固定費を追加・削除するとファイルと固定費の画面は変わるが、メイン画面は古いままになっている。
        // なので閉じた後にFixedCostRead();からファイルを読み直してメイン画面を最新にしている
        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /*
         * null チェックが2回あるけど、それぞれ何を確認している?
         * 1回目は何か行が選ばれているか(CurrentRow が null なら、何も選ばれていない)を確認している。2回目は変換に失敗してnullになっていないかを確認している
         * 
         * as FixedCost と FixedCost? の ? は何のため?
         * as FixedCostは変換に失敗するとnullを返す、
         * 普通のFixedCostにnullは入らないので?をつけてnullが入るかもしれないにしている
         * 
         */
        private void fixedDeleteButton_Click(object sender, EventArgs e)
        {
            // 削除する項目のチェック
            // 項目が選択されていなかったらメッセージを表示する
            // nullを調べる相手はCurrentRow
            if (fixedCostsDataGridView.CurrentRow == null) //メモ Selectedはその行が選択されているかのtrue/falseで表すbool型 boolはnullにならないから常にfalseになる
            {
                MessageBox.Show("削除する項目を選択してください", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 本当に削除するのか確認する
            DialogResult result = MessageBox.Show("本当に削除しますか？", "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            // 項目が選択されている状態で削除ボタンを押したら、選択されている項目を固定費の一覧から削除する
            // ステップ1 どこから取り出すか 「グリッドの→今選ばれている行の→映しているデータ」を.でたどる
            // 上記が「選ばれた行のデータ」
            FixedCost? selectedFixedCost = fixedCostsDataGridView.CurrentRow.DataBoundItem as FixedCost;

            // 変換に失敗してnullになっていないかを確認
            if (selectedFixedCost == null)
            {
                MessageBox.Show("削除する項目を選択してください", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ステップ2 固定費の一覧から削除する
            // .Deleteかと思ってたけど違った
            // なぜRemoveを使うのか？ 「この物を固定費の一覧から取り除く」という命令。Removeは取り除く対象を指定する。Deleteはメソッド自体が存在しない。
            fixedCosts.Remove(selectedFixedCost);

            // 削除したらすぐに保存する
            SaveFixedCosts();

            this.guideLabel.Text = "削除しました。";
        }
        #endregion

        #region 画面表示
        private void SetupColumns()
        {
            var cols = fixedCostsDataGridView.Columns;
            cols["Name"].HeaderText = "名前";
            cols["Category"].HeaderText = "カテゴリー";
            cols["Amount"].HeaderText = "金額";
            cols["Amount"].DefaultCellStyle.Format = "N0";
            cols["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            cols["Payee"].HeaderText = "支払先";
            cols["Memo"].HeaderText = "メモ";
        }


        // ComboBox だけ Clear() ではなく SelectedIndex = -1 なのはなぜ?
        // ComboBoxは選択なので、何も選択していない状態にするため
        //
        // 入力欄をクリアにする共通処理 カーソルも名前のテキストボックスに移す
        private void ClearInputs()
        {
            // 入力欄をクリア
            fixedNameTextBox.Clear();
            fixedCategoryComboBox.SelectedIndex = -1;
            fixedAmountTextBox.Clear();
            payeeTextBox.Clear();
            fixedMemoTextBox.Clear();
            fixedNameTextBox.Focus();
        }
        #endregion

        #region 保存・読み込み
        // 前より短くなったのはなぜ?中身の処理はどこへ行った?
        // FixedCostStorageのList<FixedCost> Load()とSave係りのほうにまとめたから。
        // 同じ処理を2か所に書かなくて済む(FixedCostForm と MainForm の両方が係に頼むだけ)
        // 直すときは係の1か所だけで済む(ファイル名や保存場所を変えるときに、直し忘れが起きない)
        private void LoadFixedCosts()
        {
            // 係に読み込んでもらい、返ってきた一覧を受け取る
            var loadedFixedCosts = FixedCostStorage.Load();
            // その一覧から1件ずつ取り出して、画面の箱(fixedCosts)に入れる
            foreach (var fixedCost in loadedFixedCosts)
            {
                fixedCosts.Add(fixedCost);
            }
        }

        // 保存用のメソッド
        private void SaveFixedCosts()
        {
            FixedCostStorage.Save(fixedCosts);
        }
        #endregion

        
    }
}
