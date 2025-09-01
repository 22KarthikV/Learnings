using SimpleCalculator_Backend;

namespace SimpleCalculatorDesign
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int fno = Convert.ToInt32(textBox1.Text);
            int sno = Convert.ToInt32(textBox2.Text);
            Calculator obj = new Calculator();
            int sum = obj.FindSum(fno, sno);
            //MessageBox.Show("Sum of Two numbers is " + sum);
            textBox3.Text = Convert.ToString(sum);
        }

    }
}
