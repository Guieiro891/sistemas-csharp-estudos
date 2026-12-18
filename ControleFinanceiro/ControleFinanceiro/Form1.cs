namespace ControleFinanceiro
{
    public partial class Form1 : Form
    {
        private List<string> extrato = new List<string>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Ganho");
            comboBox1.Items.Add("Gasto");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            decimal valor = decimal.Parse(textBox2.Text);
            
            if(comboBox1.Text == "Ganho")
            {
                decimal guardar = valor * 0.10m;
                extrato.Add($"{comboBox1.Text} | {textBox1.Text} | R$ {valor:F2} | Guardar 10%: R$ {guardar:F2}");
            }
            else if(comboBox1.Text == "Gasto")
            {
                extrato.Add($"{comboBox1.Text} | {textBox1.Text} | R$ {valor:F2}");
            }
            label1.Text = string.Join("\n", extrato);
        }

        private void label1_Click(object sender, EventArgs e)
            
        {
           
        }
    }
}
