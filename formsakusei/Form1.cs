namespace formsakusei
{
    public partial class Form1 : Form
    {


        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // 入力をキャンセル
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 空白トリム
            string text = textBox1.Text.Trim();

            // 数値として取得できるか確認
            if (!int.TryParse(text, out int value))
            {
                label1.Text = "数値を入力してください";
                return;
            }

            // 5より小さいかどうか
            bool num5 = value < 5;

            // 2の倍数かどうか
            bool num2 = (value % 2 == 0);

            // 分岐して表示
            if (num5)
            {
                if (num2)
                {
                    label1.Text = "5より小さい2の倍数";
                }
                else
                {
                    label1.Text = "5より小さい2の倍数ではない";
                }
            }

            else
            {

                if (num2)
                {
                    label1.Text = "5以上 2の倍数";
                }
                else
                {
                    label1.Text = "5以上 2の倍数ではない";
                }

            }
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            string input = textBox2.Text ?? string.Empty;
            input = input.Trim();

            if (string.IsNullOrEmpty(input))
            {
                // 入力がない場合
                SetLabel("からっぽ", Color.Yellow);
            }
            else
            {
                // 入力がある場合、チェックメソッドを呼び出す
                CheckInputContents(input);
            }
        }

        // 入力内容チェックメソッド（要件）
        private void CheckInputContents(string input)
        {
            // 「山」「海」が含まれているか判定（単純な部分一致）
            bool Yama = input.Contains("山");
            bool Umi = input.Contains("海");

            if (Yama && Umi)
            {
                SetLabel("どちらも含まれている", Color.Red);
            }
            else if (Yama)
            {
                SetLabel("山が含まれている", Color.Green);
            }
            else if (Umi)
            {
                SetLabel("海が含まれている", Color.Blue);
            }
            else
            {
                SetLabel("どちらも含まれてない", Color.Black);
            }
        }

        // ラベル表示をまとめるヘルパー（テキストと色を設定）
        private void SetLabel(string text, Color color)
        {
            label2.Text = text;
            label2.ForeColor = color;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
