using System.ComponentModel;
using System.Text.Json;

namespace KakeiboApp
{
    // この画面は何する画面?
    // 家計簿の記録をする画面。固定費はこちらの画面で家計簿に記録される。
    public partial class MainForm : Form
    {
        /* records と selectedRecords の2つの箱は、それぞれ何を入れている?なぜ2つ必要?
         * recordsは収支のデータの一覧、selectedRecordsは選んだ年月の分を入れておく一覧
         * 
         * recordsは画面に通知を出さないのでList
         * 
         * RecordsFileName に const が付いているのはなぜ?
         * 収支データの一覧のファイル名で、名前が変わるわけではないので定数にしているため
         * 
         * currentMonth は、なぜ今日の日付そのままではなく「その月の1日」にしている?
         * RefreshDisplay は currentMonth の年と月、UpdateSummary は年だけを見ている
         * 日はどこでも使っていない
         * この変数は「12月8日」という日付ではなく「2026年12月」という月を表したい
         * だから日を1日にそろえて、「これは月を表す値だよ」とわかるようにしている
         * 
         * MainForm にも fixedCosts があるけど、FixedCostForm の fixedCosts と同じもの?別のもの?
         * 固定費の画面で箱に追加しても、メイン画面の箱には入らない
         * 2つの箱をそろえるために、同じファイルから読み直している(FixedCostRead)
         * FixedCostRead();から処理が続く。固定費を追加・削除するとファイルと固定費の画面は変わるが、メイン画面は古いままになっている。
         * なので閉じた後にFixedCostRead();からファイルを読み直してメイン画面を最新にしている
         */
        #region フィールド
        // recordsは画面に通知を出さないのでListに変更
        private readonly List<Record> records = new List<Record>();

        // RecordsFileName が const ではなく static readonly なのはなぜ?
        //ドキュメントの場所はPCごとに違い、アプリを動かすまで決まらないため
        private static readonly string RecordsFileName = DataFolder.GetFilePath("kakeiborecords.json");
        private static readonly string BrokenRecordsFileName = DataFolder.GetFilePath("kakeiborecords_broken.json");

        // 表示用の一覧：選んだ年月の分だけを入れておく箱。画面はこっちを映す
        private readonly BindingList<Record> selectedRecords = new BindingList<Record>();

        // この変数は「12月8日」という日付ではなく「2026年12月」という月を表したい
        // だから日を1日にそろえて、「これは月を表す値だよ」とわかるようにしている
        private DateTime currentMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

        // 固定費の一覧を持つ箱を作成する
        private readonly BindingList<FixedCost> fixedCosts = new BindingList<FixedCost>();

        #endregion

        /*
         * 中でやっていることを順番に書くと?
         * 画面に帳簿を映す→カラム名を日本語にする→JSONファイルからデータを読み込む→選んだ年月の分に画面を更新する→読み込んだデータで合計を表示する→固定費の呼び込みを行う→案内を書き換える
         * 
         * fixedCostComboBox.DisplayMember = "Name" がないと、ComboBox には何が表示される?
         * fixedCostの変数名が表示される？(試してみたらkakeiboApp.fixedCostと表示された)
         * 
         * LoadRecords() より先に RefreshDisplay() を呼んだらどうなる?(順番の意味)
         * 起動したときは一覧に何も表示されていない。追加後に表示される
         */
        #region コンストラクタ
        // アプリ起動時に1回だけ動く準備の場所
        public MainForm()
        {
            InitializeComponent();

            // カテゴリーをCategories.csから入れる
            categoryComboBox.Items.AddRange(Categories.AllCategories);
            // この画面はこの帳簿を映してね とつなぐ
            recordsDataGridView.DataSource = selectedRecords;
            fixedCostComboBox.DataSource = fixedCosts;
            fixedCostComboBox.DisplayMember = "Name";
            // 列名が英語のままなので日本語にする
            SetupColumns();

            // JSONファイルからデータを読み込む
            LoadRecords();

            // 表示を「選んだ年月の分」に更新するメソッド
            RefreshDisplay();

            // 読み込んだデータで合計を表示する
            UpdateSummary();

            // 固定費の読み込みを呼ぶ
            FixedCostRead();

            this.guideLabel.Text = "支出が選ばれています。お金が入ったときは『収入』を選んでください";
        }
        #endregion

        /*
         * 追加ボタン:追加したあと monthPicker.Value = record.Date; をしているのはなぜ?
         * 追加したデータに登録されている月に表示を変えるため。これがあることによって過去月にデータを登録しても登録されたことが一目でわかる
         * 
         * 追加ボタン:最後に呼んでいるメソッドがいくつかあるけど、それぞれ何のため?
         * 入力欄をクリアは次に同じデータを追加しないようにするため。追加されたことが視覚的にもわかりやすくするため
         * 追加したらすぐに保存するは、保存のタイミングを決めたため。保存ボタンを押すより楽になるから
         * 表示を選んだ年月にするは追加されたものがすぐ確認できるようにするため
         * 収支の合計を計算しなおすは追加されたものがあるので、収支をすぐわかるようにするため
         * 
         * 削除ボタン:FixedCostForm の削除ボタンと比べて、同じところと違うところは?
         * チェック→確認→削除するの流れは一緒。表示する月の切り替え、収支の合計の表示切り替え　これは固定費では不要なので固定費にはない
         * 
         * ◀▶ボタン:AddMonths(-1) のあと、なぜ自分で RefreshDisplay() を呼ばなくても表示が変わる?
         * monthPicker_ValueChanged(object sender, EventArgs e)で呼んでいるから。
         * 
         * monthPicker.Value が変わると、何が起きてmonthPicker_ValueChanged が呼ばれるのか
         * ◀▶ボタンがクリックされprevMonthButton_Click が呼ばれる
         * その中で monthPicker.Value を1か月前に書き換える
         * monthPicker が「値が変わった!」と気づく
         * monthPicker が monthPicker_ValueChanged を自動で呼ぶ
         * その中で currentMonth を更新して、RefreshDisplay と UpdateSummary を呼ぶ
         */
        #region イベントハンドラ
        private void fixedCostToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var fixedCostForm = new FixedCostForm();
            fixedCostForm.ShowDialog();
            FixedCostRead();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            // 入力チェック
            if (categoryComboBox.SelectedIndex < 0)
            {
                MessageBox.Show("カテゴリを選択してください。");
                return;
            }

            // 文字を数値に変換出来たらtrue、できなかったらfalseで返す
            if (!int.TryParse(amountTextBox.Text, out int amount) || amount <= 0) // outは「結果をこの変数に入れて返すよ」という意味
            {
                MessageBox.Show("金額は1以上の数値を入力してください。");
                return;
            }

            // Recordを作って一覧に追加
            var record = new Record
            {
                Date = dateTimePicker.Value.Date,
                Category = categoryComboBox.Text,
                Amount = amount,
                Shop = shopTextBox.Text,
                IsIncome = incomeRadioButton.Checked,
                Memo = memoTextBox.Text
            };
            records.Add(record);

            //monthPicker.Value = dateTimePicker.Value.Date;
            monthPicker.Value = record.Date;

            // 入力欄をクリア
            ClearInputs();

            // 追加したらすぐに保存する
            SaveRecords();

            // 表示を「選んだ年月の分」に更新する
            RefreshDisplay();

            // 収入や支出の合計を計算しなおす
            UpdateSummary();

            this.guideLabel.Text = "追加しました。";
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            // 削除する項目のチェック
            // 項目が選択されていなかったらメッセージを表示する
            // nullを調べる相手はCurrentRow
            if (recordsDataGridView.CurrentRow == null) //メモ Selectedはその行が選択されているかのtrue/falseで表すbool型 boolはnullにならないから常にfalseになる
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

            // 項目が選択されている状態で削除ボタンを押したら、選択されている項目を帳簿から削除する
            // ステップ1 どこから取り出すか 「グリッドの→今選ばれている行の→映しているデータ」を.でたどる
            // 上記が「選ばれた行のデータ」
            // ステップ2 型を変換する ①はobject型(中身がわからない箱)として扱われる そのままだと帳簿(List<Record>)から削除できないので、中身はRecordだと教える。それがas Record
            Record? selectedRecord = recordsDataGridView.CurrentRow.DataBoundItem as Record;

            // 変換に失敗してnullになっていないかを確認
            if (selectedRecord == null)
            {
                MessageBox.Show("削除する項目を選択してください", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ステップ3 帳簿から削除する
            // .Deleteかと思ってたけど違った
            // なぜRemoveを使うのか？ 「この物を帳簿から取り除く」という命令。Removeは取り除く対象を指定する。Deleteはメソッド自体が存在しない。
            records.Remove(selectedRecord);

            // 削除したらすぐに保存する
            SaveRecords();

            // 表示を「選んだ年月の分」に更新するメソッド
            RefreshDisplay();

            // 収入や支出の合計を計算しなおす
            UpdateSummary();

            this.guideLabel.Text = "削除しました。";

            SetNormalMode();
        }

        // 日づけを選択した時の処理
        private void monthPicker_ValueChanged(object sender, EventArgs e)
        {
            // ピッカーで選ばれた年月を currentMonth に入れる(1日にそろえる)→ RefreshDisplay → 合計も更新
            currentMonth = new DateTime(monthPicker.Value.Year, monthPicker.Value.Month, 1);

            // 表示を「選んだ年月の分」に更新するメソッド
            RefreshDisplay();

            // 収入や支出の合計を計算しなおす
            UpdateSummary();
        }

        private void prevMonthButton_Click(object sender, EventArgs e)
        {
            monthPicker.Value = monthPicker.Value.AddMonths(-1);
        }

        private void nextMonthButton_Click(object sender, EventArgs e)
        {
            monthPicker.Value = monthPicker.Value.AddMonths(1);
        }

        private void dateTimePicker_Enter(object sender, EventArgs e)
        {
            this.guideLabel.Text = "カレンダーマークを押して日付を選択してね。";
        }

        private void categoryComboBox_Enter(object sender, EventArgs e)
        {
            this.guideLabel.Text = "支出なら何に使ったか(食費、生活用品等)、収入ならどこから入ったかを選択してね。";
        }

        private void amountTextBox_Enter(object sender, EventArgs e)
        {
            this.guideLabel.Text = "金額を数字で入力してね。";
        }

        private void shopTextBox_Enter(object sender, EventArgs e)
        {
            this.guideLabel.Text = "お店の名前を入力してね。(書かなくても大丈夫)";
        }

        private void memoTextBox_Enter(object sender, EventArgs e)
        {
            this.guideLabel.Text = "メモしておきたい事を入力してね。(書かなくても大丈夫)";
        }

        private void addButton_Enter(object sender, EventArgs e)
        {
            this.guideLabel.Text = "入力内容に間違えがなければ『追加』を押してね。";
        }

        private void incomeRadioButton_Enter(object sender, EventArgs e)
        {
            this.guideLabel.Text = "お金が入ったときは『収入』、使ったときは『支出』を選んでね";
        }

        private void recordsDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (recordsDataGridView.CurrentRow == null) //メモ Selectedはその行が選択されているかのtrue/falseで表すbool型 boolはnullにならないから常にfalseになる
            {
                return;
            }

            // 選択した行の値が各入力欄に表示される
            Record? selectedRecord = recordsDataGridView.CurrentRow.DataBoundItem as Record;
            // 変換に失敗してnullになっていないかを確認
            if (selectedRecord == null)
            {
                return;
            }

            // レコードの中身を書き換える
            //Date = dateTimePicker.Value.Date,
            dateTimePicker.Value = selectedRecord.Date;
            //Category = categoryComboBox.Text,
            categoryComboBox.Text = selectedRecord.Category;
            //Amount = amount,
            amountTextBox.Text = selectedRecord.Amount.ToString();
            //Shop = shopTextBox.Text,
            shopTextBox.Text = selectedRecord.Shop;
            //IsIncome = incomeRadioButton.Checked,
            incomeRadioButton.Checked = selectedRecord.IsIncome;
            expenseRadioButton.Checked = !selectedRecord.IsIncome;

            //Memo = memoTextBox.Text
            memoTextBox.Text = selectedRecord.Memo;

            // 編集モードに入る
            SetEditMode();

            this.guideLabel.Text = "編集中だよ。直したら『更新』、やめるときは『入力をやめる』を押してね";

        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            // 行が選ばれているかチェック
            if (recordsDataGridView.CurrentRow == null) //メモ Selectedはその行が選択されているかのtrue/falseで表すbool型 boolはnullにならないから常にfalseになる
            {
                MessageBox.Show("更新する項目を選択してください", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 選ばれた行のRecordを取り出す
            Record? selectedRecord = recordsDataGridView.CurrentRow.DataBoundItem as Record;

            // nullチェックを入れる
            if (selectedRecord == null)
            {
                MessageBox.Show("更新する項目を選択してください", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 入力チェック:カテゴリーと金額
            if (categoryComboBox.SelectedIndex < 0)
            {
                MessageBox.Show("カテゴリを選択してください。");
                return;
            }

            // 文字を数値に変換出来たらtrue、できなかったらfalseで返す
            if (!int.TryParse(amountTextBox.Text, out int amount) || amount <= 0) // outは「結果をこの変数に入れて返すよ」という意味
            {
                MessageBox.Show("金額は1以上の数字で入力してください。");
                return;
            }

            //if (amountTextBox.Text == null)
            //{
            //    MessageBox.Show("金額を入力してください。");
            //    return;
            //}

            // 取り出したRecordの中身を、入力欄の値で書き換える
            // 行をクリックしたとき:入力欄 = selectedRecord.プロパティ;
            //更新ボタン: selectedRecord.プロパティ = 入力欄;
            //Date = dateTimePicker.Value.Date,
            selectedRecord.Date = dateTimePicker.Value.Date;
            //Category = categoryComboBox.Text,
            selectedRecord.Category = categoryComboBox.Text;
            //Amount = amount,
            selectedRecord.Amount = amount;
            //Shop = shopTextBox.Text,
            selectedRecord.Shop = shopTextBox.Text;
            //IsIncome = incomeRadioButton.Checked,
            selectedRecord.IsIncome = incomeRadioButton.Checked;
            //!selectedRecord.IsIncome = expenseRadioButton.Checked;
            //Memo = memoTextBox.Text
            selectedRecord.Memo = memoTextBox.Text;

            monthPicker.Value = selectedRecord.Date;

            // 入力欄をクリア
            ClearInputs();

            // 更新したらすぐに保存する
            SaveRecords();

            RefreshDisplay();

            // 収入や支出の合計を計算しなおす
            UpdateSummary();

            this.guideLabel.Text = "更新しました。";

            SetNormalMode();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            // 入力欄をクリア
            ClearInputs();

            // 日付を今日の日付に戻す
            dateTimePicker.Value = DateTime.Today;

            // カテゴリーをクリアする
            categoryComboBox.SelectedIndex = -1;
            // 収入 / 支出:支出に戻す
            expenseRadioButton.Checked = true;

            // 案内ラベルに表示する
            this.guideLabel.Text = "編集モードを取り消したよ";

            SetNormalMode();
        }

        private void fixedCostComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 選ばれている固定費を取り出す
            FixedCost? selectedFixedCost = fixedCostComboBox.SelectedItem as FixedCost;
            // 取り出せなければ(何も選ばれていなけれ)終わる
            // 変換に失敗してnullになっていないかを確認
            if (selectedFixedCost == null)
            {
                return;
            }
            // 入力欄に入れる(名前→メモ、カテゴリー、金額、支払先→お店)
            // レコードの中身を書き換える
            //Category = categoryComboBox.Text,
            categoryComboBox.Text = selectedFixedCost.Category;
            //Amount = amount,
            amountTextBox.Text = selectedFixedCost.Amount.ToString();
            //Shop = shopTextBox.Text,
            shopTextBox.Text = selectedFixedCost.Payee;
            //Memo = memoTextBox.Text
            memoTextBox.Text = selectedFixedCost.Name;

            // カテゴリーが収入用なら収入、そうでなければ支出に切り替える ==で比べる
            //if (selectedFixedCost.Category == "給料" || selectedFixedCost.Category = "年金" || selectedFixedCost.Category = "その他の収入")
            if (IsIncomeCategory(selectedFixedCost.Category))
            {
                incomeRadioButton.Checked = true;
            }
            else
            {
                expenseRadioButton.Checked = true;
            }
        }

        private void categoryComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            // なにも選ばれていないとき
            if (categoryComboBox.SelectedIndex < 0)
            {
                return;
            }
            // カテゴリーが収入用なら収入、そうでなければ支出に切り替える
            if (IsIncomeCategory(categoryComboBox.Text))
            {
                incomeRadioButton.Checked = true;
            }
            else
            {
                expenseRadioButton.Checked = true;
            }
        }

        private void summaryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 1. 集計画面を作る(全部のデータと、今見ている月を渡す)
            var summaryForm = new SummaryForm(records,currentMonth);
            // 2. 集計画面を開く(閉じるまでメイン画面は触れない)
            summaryForm.ShowDialog();
        }
        #endregion

        #region 画面表示
        /* 列の名前("Date" や "Amount")は、どこから来ている?(ヒント:Record.cs)
         * Records.csで定義したクラスから
         * 
         * IsIncome の列を非表示にしているのはなぜ?代わりに何の列を見せている?
         * 収入の列にチェックボックスで表示されてしまうから。代わりに収支の種類で見せている。
         * 
         * この中に Kind があるのに、Record.cs の Kind には { get; set; } がない。それでも列として表示されるのはなぜ?
         * Recordsで式を定義し、代わりに答えているから
         * 
         */
        // 列の見出しや表示形式を整える
        private void SetupColumns()
        {
            var cols = recordsDataGridView.Columns;
            cols["Date"].HeaderText = "日付";
            cols["Date"].DefaultCellStyle.Format = "yyyy/MM/dd";
            cols["Category"].HeaderText = "カテゴリー";
            cols["Amount"].HeaderText = "金額";
            cols["Amount"].DefaultCellStyle.Format = "N0";
            cols["Amount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            cols["IsIncome"].HeaderText = "収入";
            cols["Memo"].HeaderText = "メモ";
            cols["Kind"].HeaderText = "収支";
            cols["IsIncome"].Visible = false; // IsIncome列は非表示
            cols["Shop"].HeaderText = "お店";
        }

        /* 今月・今年・全期間は、それぞれどの箱から計算している?なぜその箱?
         * 今月はselectedRecords,今年と全期間はrecords(今年の帳簿から)。
         * 
         * 週末に表示切り替えを作ると、今月の集計で困ることがある(以前話した「落とし穴A」)。何が起きる?
         * 支出しか表示されなくなり、収入がないのでマイナスになる
         */
        // 収入・支出・残高を計算して表示
        private void UpdateSummary()
        {
            // 今月
            // selectedRecords.Where(r => r.IsIncome)は「帳簿から収入の行だけ取り出す」、.Sum(r => r.Amount)はその金額を合計する
            // r => ... は「1件ずつ r と呼んで、こう判定・計算する」という書き方(ラムダ式)
            int monthIncome = selectedRecords.Where(r => r.IsIncome).Sum(r => r.Amount);
            int monthExpense = selectedRecords.Where(r => !r.IsIncome).Sum(r => r.Amount);
            int monthBalance = monthIncome - monthExpense;

            summaryLabel.Text = $"今月　収入 {monthIncome:N0}円 支出 {monthExpense:N0}円 残高 {monthBalance:N0}円";

            // 今年　帳簿(records)から、日付の年が見ている月(currentMonth)の年と同じものを拾う
            //var monthRecords = records.Where(r => r.Date.Year == currentMonth.Year)
            //int yearIncome = records.Where(r => r.Date.Year == currentMonth.Year).Where(r => r.IsIncome).Sum(r => r.Amount);
            //int yearExpense = records.Where(r => r.Date.Year == currentMonth.Year).Where(r => !r.IsIncome).Sum(r => r.Amount);

            // 上でもいいが、下のほうが短くて読みやすい
            // まず、帳簿からその年の分だけを拾って箱に入れておく
            var yearsRecords = records.Where(r => r.Date.Year == currentMonth.Year);
            // その箱から、収入だけ・支出だけを拾って合計する
            int yearIncome = yearsRecords.Where(r => r.IsIncome).Sum(r => r.Amount);
            int yearExpense = yearsRecords.Where(r => !r.IsIncome).Sum(r => r.Amount);
            int yearBalance = yearIncome - yearExpense;

            yearSummaryLabel.Text = $"{currentMonth.Year}年　収入 {yearIncome:N0}円 支出 {yearExpense:N0}円 残高 {yearBalance:N0}円";

            // 全期間
            int totalIncome = records.Where(r => r.IsIncome).Sum(r => r.Amount);
            int totalExpense = records.Where(r => !r.IsIncome).Sum(r => r.Amount);
            int totalBalance = totalIncome - totalExpense;

            totalSummaryLabel.Text = $"全期間　収入 {totalIncome:N0}円 支出 {totalExpense:N0}円 残高 {totalBalance:N0}円";
        }

        /* 最初に selectedRecords.Clear() をしないと、どうなる?
         * それまで表示していた月が表示されたまま、その下にどんどん足されていく
         * 
         * Where と OrderBy は、それぞれ何をしている?
         * Whereは条件を拾う。OrderByはどの順番に並び替えるか決める
         * 
         * 週末に「収入が上 → 食費 → 生活用品費…」の並び順を作るとしたら、どこを変えることになりそう?
         * .OrderBy(r => r.Date);の部分
         */
        // 表示を「選んだ年月の分」に更新するメソッド
        private void RefreshDisplay()
        {
            // 表示用の一覧をクリアする
            selectedRecords.Clear();

            // 帳簿から選んだ年月の分を拾ってくる
            // 「r の日付の年 == 今見ている月の年 かつ r の日付の月 == 今見ている月の月」
            var monthRecords = records.Where(r => r.Date.Year == currentMonth.Year && r.Date.Month == currentMonth.Month)
            // 拾って来た中身を日付順に並び変える
            // records.Where(条件).OrderBy(何の順番か)
            .OrderBy(r => r.Date);
            // 表示用の一覧に入れなおす
            foreach (var item in monthRecords)
            {
                selectedRecords.Add(item);
            }
        }

        /* 2つに分けてメソッドにしたのはなぜ?(呼んでいる場所がいくつあるか数えてみてください)
         * 呼んでいる場所は3か所。編集時に誤って追加しないようにするため
         */
        // ボタンをふだんの状態(追加できる・更新とやめるは使えない)に戻す
        private void SetNormalMode()
        {
            addButton.Enabled = true;
            updateButton.Enabled = false;
            cancelButton.Enabled = false;
        }

        // 編集モードに入る
        private void SetEditMode()
        {
            addButton.Enabled = false;
            updateButton.Enabled = true;
            cancelButton.Enabled = true;
        }

        /* 日付とカテゴリーはクリアしていない。なぜ?
         * 同じ日に同じカテゴリーを入れる可能性があるから。違うカテゴリーの場合はカテゴリーを変えるだけで済む
         * 
         * 最後にカーソルを金額の欄に移しているのはなぜ?
         * すぐに金額を入れられるように
         * 
         */
        // 入力欄をクリアにする共通処理 カーソルも金額のテキストボックスに移す
        private void ClearInputs()
        {
            // 入力欄をクリア
            amountTextBox.Clear();
            memoTextBox.Clear();
            amountTextBox.Focus();
            shopTextBox.Clear();
        }

        /* 戻り値が bool なのはなぜ?
         * 判定をしているから
         * 
         * このメソッドを作る前は、同じ判定をどこに書いていた?まとめて何がうれしい?
         * 2か所？
         */
        // 収入用のカテゴリーかどうかを調べる(収入用なら true)
        // Categories.cs に任せる形にします。
        //中の return の行を、Categories.IsIncome(category) の結果を返す1行に変える
        //メソッド自体は消さずに残します。呼んでいる2か所(固定費の ComboBox とカテゴリーの ComboBox)を直さなくて済むからです
        private bool IsIncomeCategory(string category)
        {
            return Categories.IsIncome(category);
        }

        #endregion

        #region 保存・読み込み

        /* LoadRecords:壊れたファイルを消さずに、名前を変えて残しているのはなぜ?
         * 記録されてるデータを残すため。
         */
        // 読み込み用のメソッド
        private void LoadRecords()
        {
            //  読み込むファイルのパスにファイルがあるかをチェックする
            if (!File.Exists(RecordsFileName))
            {
                //  もしファイルがなければ処理を終了する
                return;
            }

            try
            {
                // エラーが起きるかもしれない処理
                //  ファイルがあれば、ファイルの中身を読みこむ
                string jsonString = File.ReadAllText(RecordsFileName);
                //  Recordの一覧に戻す
                var loadedRecords = JsonSerializer.Deserialize<List<Record>>(jsonString);

                //　1件ずつ帳簿に入れる nullだったら処理を終了する
                if (loadedRecords == null)
                {
                    return;
                }

                foreach (var record in loadedRecords)
                {
                    records.Add(record);
                }
            }
            catch (JsonException)// 今回exは使わない。表示してもお母さんはわからないから。
            {
                // エラーが起きたときにやること
                // 壊れたファイルを別の名前に変えて避難させる
                File.Move(RecordsFileName, BrokenRecordsFileName, true);
                /*
                 * File.Move は何も返さないメソッドなので、string jsonString = の部分はいりません。
                 * SaveRecords() を呼ぶときのように、1行の命令として書きます。
                 * File.Move の3つ目は「移動先に同じ名前のファイルがあったら、上書きしていいか」を true / false で答える欄です。
                 */

                // メッセージを出す
                MessageBox.Show("家計簿データが読み込めませんでした。征弘に連絡してください", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

        }

        /* FixedCostRead:最初に Clear() しないと、固定費の画面を開いて閉じるたびにどうなる?
         * それまで表示していた固定費が表示されたまま、その下にどんどん足されていく
         */
        // 固定費の読み込み
        private void FixedCostRead()
        {
            // 固定費の箱(fixedCosts)を空にする
            fixedCosts.Clear();
            // 係に読み込んでもらい、返ってきた一覧を受け取る
            var loadedFixedCosts = FixedCostStorage.Load();
            // その一覧から1件ずつ取り出して、画面の箱(fixedCosts)に入れる
            foreach (var fixedCost in loadedFixedCosts)
            {
                fixedCosts.Add(fixedCost);
            }

            // 固定費をクリアする
            fixedCostComboBox.SelectedIndex = -1;
        }

        /* SaveRecords:records と selectedRecords、保存しているのはどっち?なぜそっち?
         * records。帳簿全体を記録するため。selectedRecordsは選択されている年月のものを表示する用だから。
         */
        // 保存用のメソッド
        private void SaveRecords()
        {
            // 帳簿全体を文字に変換する
            string jsonString = JsonSerializer.Serialize(records);
            // 文字をファイルに書き込む
            File.WriteAllText(RecordsFileName, jsonString);
        }


        #endregion


        
    }
}
