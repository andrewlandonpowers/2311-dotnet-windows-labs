namespace CalculateLetterGrade
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        decimal numberGrade;

        string letterGrade;

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (numberGrade > 90) { letterGrade = "A"; }
            else if (numberGrade > 80 && numberGrade < 90) { letterGrade = "B"; }
            else if (numberGrade > 70 && numberGrade < 80) { letterGrade = "C"; }
            else if (numberGrade > 60 && numberGrade < 70) { letterGrade = "D"; }
            else if (numberGrade < 60) { letterGrade = "E"; }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtNumberGrade_TextChanged(object sender, EventArgs e)
        {
            numberGrade = Convert.ToDecimal(Text);
        }
    }
}
