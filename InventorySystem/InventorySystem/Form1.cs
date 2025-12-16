namespace InventorySystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            label1.Left = panel1.Left + (panel1.Width - label1.Width)/2;
            button1.Top = (panel3.Height - button1.Height) / 2;
        }

        bool edit = false;

        private Panel CreateInputPanel(MaskedTextBox targetTextBox, bool isAdd)
        {
            Panel inputPanel = new Panel();
            inputPanel.BorderStyle = BorderStyle.Fixed3D;
            inputPanel.Width = 200;
            inputPanel.Height = 200;
            inputPanel.Top = (this.ClientSize.Height - inputPanel.Height) / 2;
            inputPanel.Left = (this.ClientSize.Width - inputPanel.Width) / 2;

            MaskedTextBox inputTextBox = new MaskedTextBox();
            inputTextBox.Mask = "00000";
            inputTextBox.Text = "";
            inputTextBox.Width = 100;
            inputTextBox.Left = (inputPanel.Width - inputTextBox.Width) / 2;
            inputTextBox.Top = (inputPanel.Height - inputTextBox.Height) / 2;

            Label inputLabel = new Label();
            inputLabel.Text = "Ədəd daxil edin:";
            inputLabel.Width = 200;
            inputLabel.Font = new Font(inputLabel.Font.FontFamily, 9);
            inputLabel.Left = (inputPanel.Width - inputTextBox.Width) / 2;
            inputLabel.Top = inputTextBox.Top - 40;

            Button okButton = new Button();
            okButton.Text = "OK";
            okButton.Width = 40;
            okButton.Height = 40;
            okButton.Left = (inputPanel.Width -  okButton.Width) / 2;
            okButton.Top = inputTextBox.Bottom + 25;


            okButton.Click += (s, e) =>
            {
                if (inputTextBox.Text != "")
                {
                    int value = int.Parse(inputTextBox.Text);
                    int current = int.Parse(targetTextBox.Text);

                    if (isAdd)
                        targetTextBox.Text = (current + value).ToString();
                    else
                    {
                        int newVal = current - value;
                        if (newVal < 0) newVal = 0;
                        targetTextBox.Text = newVal.ToString();
                    }
                }

                flowLayoutPanel1.Enabled = true;
                inputPanel.Visible = false;
                this.Controls.Remove(inputPanel);
                inputPanel.Dispose();
            };


            inputPanel.Controls.Add(inputTextBox);
            inputPanel.Controls.Add(inputLabel);
            inputPanel.Controls.Add(okButton);


            return inputPanel;
        }

        private Panel CreateProductPanel()
        {
            Panel panel = new Panel();
            panel.Width = flowLayoutPanel1.Width;
            panel.Height = 80;
            panel.BackColor = Color.FromArgb (167, 199, 231);

            TextBox textBoxName = new TextBox();
            textBoxName.Enabled = false;
            textBoxName.Font = new Font(textBoxName.Font.FontFamily, 15);
            textBoxName.Width = 220;
            textBoxName.Left = labelName.Left;
            textBoxName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxName.Top = (panel.Height - textBoxName.Height)/2;

            MaskedTextBox textBoxCount = new MaskedTextBox();
            textBoxCount.Enabled = false;
            textBoxCount.Font = new Font(textBoxCount.Font.FontFamily, 15);
            textBoxCount.Width = 100;
            textBoxCount.Left = labelQuantity.Left;
            textBoxCount.Top = textBoxName.Top;
            textBoxCount.Mask = "00000";
            textBoxCount.Text = "0";

            Button buttonPlus = new Button();
            buttonPlus.Enabled = true;
            buttonPlus.BackgroundImage = Image.FromFile(@"images/plus_icon.png");
            buttonPlus.BackgroundImageLayout = ImageLayout.Zoom;
            buttonPlus.BackColor = Color.White;
            buttonPlus.Height = textBoxName.Height;
            buttonPlus.Width = textBoxName.Height;
            buttonPlus.Left = labelOperation.Left;
            buttonPlus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonPlus.Top = textBoxName.Top;

            Button buttonMinus = new Button();
            buttonMinus.Enabled = true;
            buttonMinus.BackgroundImage = Image.FromFile(@"images/minus_icon.png");
            buttonMinus.BackgroundImageLayout = ImageLayout.Zoom;
            buttonMinus.BackColor = Color.White;
            buttonMinus.Height = textBoxName.Height;
            buttonMinus.Width = textBoxName.Height;
            buttonMinus.Left = buttonPlus.Left + 55;
            buttonMinus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonMinus.Top = textBoxName.Top;

            Button buttonEdit = new Button();
            buttonEdit.BackgroundImage = Image.FromFile(@"images/edit_icon.png");
            buttonEdit.BackColor = Color.White;
            buttonEdit.BackgroundImageLayout = ImageLayout.Zoom;
            buttonEdit.Height = textBoxName.Height;
            buttonEdit.Width = textBoxName.Height;
            buttonEdit.Left = buttonMinus.Left + 55;
            buttonEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonEdit.Top = textBoxName.Top;

            Button buttonOkay = new Button();
            buttonOkay.Visible = false;
            buttonOkay.BackgroundImage = Image.FromFile(@"images/tick_icon.png");
            buttonOkay.BackColor = Color.White;
            buttonOkay.BackgroundImageLayout = ImageLayout.Zoom;
            buttonOkay.Height = textBoxName.Height;
            buttonOkay.Width = textBoxName.Height;
            buttonOkay.Left = buttonEdit.Left + 55;
            buttonOkay.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonOkay.Top = textBoxName.Top;

            Button buttonDelete = new Button();
            buttonDelete.BackgroundImage = Image.FromFile(@"images/delete_icon.png");
            buttonDelete.BackColor = Color.White;
            buttonDelete.BackgroundImageLayout = ImageLayout.Zoom;
            buttonDelete.Height = textBoxName.Height;
            buttonDelete.Width = textBoxName.Height;
            buttonDelete.Left = buttonOkay.Left + 55;
            buttonDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonDelete.Top = textBoxName.Top;

            buttonEdit.Click += (s, e) =>
            {
                edit = true;
                buttonOkay.Visible = true;
                buttonEdit.Visible = false;
                buttonDelete.Visible = false;
                buttonPlus.Visible = false;
                buttonMinus.Visible = false;
                textBoxName.Enabled = true;
                textBoxName.Focus();
            };

            buttonOkay.Click += (s, e) =>
            {
                edit = false;
                buttonOkay.Visible = false;
                buttonEdit.Visible = true;
                buttonDelete.Visible = true;
                buttonPlus.Visible = true;
                buttonMinus.Visible = true;
                textBoxName.Enabled = false;
            };

            buttonDelete.Click += (s, e) =>
            {
                edit = false;
                Panel parentPanel = (Panel)((Button)s).Parent;
                flowLayoutPanel1.Controls.Remove(parentPanel);
                parentPanel.Dispose();
            };

            buttonPlus.Click += (s, e) =>
            {
                Panel p = CreateInputPanel(textBoxCount, true);
                this.Controls.Add(p);
                p.BringToFront();
                flowLayoutPanel1.Enabled = false;
            };

            buttonMinus.Click += (s, e) =>
            {
                Panel p = CreateInputPanel(textBoxCount, false); // false = subtract
                this.Controls.Add(p);
                p.BringToFront();
                flowLayoutPanel1.Enabled = false;
            };

            /* EVENTS
            btnPlus.Click += (s, e) => ChangeQty(txtQty, +1);
            btnMinus.Click += (s, e) => ChangeQty(txtQty, -1);
            btnEdit.Click += (s, e) => EditProduct(txtName, txtQty);*/

            panel.Controls.Add(textBoxName);
            panel.Controls.Add(textBoxCount);
            panel.Controls.Add(buttonPlus);
            panel.Controls.Add(buttonMinus);
            panel.Controls.Add(buttonEdit);
            panel.Controls.Add(buttonOkay);
            panel.Controls.Add(buttonDelete);

            return panel;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(edit)
            {
                MessageBox.Show("Yeni məhsul quraşdırılmayıb!", "Diqqət");
            }

            else
            {
                Panel p = CreateProductPanel();
                flowLayoutPanel1.Controls.Add(p);
                edit = true;
            }
        }

    }
}
