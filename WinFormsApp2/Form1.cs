namespace WinFormsApp2
{
    public partial class frmBlinds : Form
    {
        public frmBlinds()
        {
            InitializeComponent();
        }


        private void btnCalc_Click(object sender, EventArgs e)
        {
            double widthCm;
            double heightCm;

            if (double.TryParse(txtWidth.Text, out widthCm) && double.TryParse(txtHeight.Text, out heightCm))
            {
                double widthM = widthCm / 100.0;
                double heightM = heightCm / 100.0;

                double area = widthM * heightM;

                double price = 0;

                if (rbtAluminium.Checked == true)
                {
                    price = 400.0; 
                }
                else if (rbtPlastic.Checked == true)
                {
                    price = 190.0; 
                }

                double total = area * price;

                lblResult.Text = "Вартість: " + total.ToString("F2") + " грн.";
            }
            else
            {
                lblResult.Text = "Вартість: Помилка вводу!";
                MessageBox.Show("Будь ласка, заповніть поля 'Ширина' та 'Висота' цифрами!", "Увага");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
