using Exercicio01.Exercicio01;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Exercicio01
{
     
    public partial class GerarClasse_form : Form
    {
        GerarClasse umaclasse = new GerarClasse();
        public GerarClasse_form()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            listBox1.Items.Clear();
            textBox3.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Digite o nome da propriedade primeiro!");
                return;
            }

            // Cria o objeto Propriedade
            Propriedade p = new Propriedade();
            p.setNome(textBox1.Text.ToLower());
            p.setTipo(comboBox1.SelectedItem.ToString());

            // Adiciona o objeto direto no ListBox
            listBox1.Items.Add(p);

            textBox1.Clear();
            textBox1.Focus();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            List<Propriedade> listaPropriedades = new List<Propriedade>();

            foreach (var item in listBox1.Items)
            {
                // Converte o item do ListBox de volta para o tipo Propriedade
                listaPropriedades.Add((Propriedade)item);
            }

            umaclasse.setNomeClasse(textBox2.Text);
            umaclasse.setPropriedades(listaPropriedades);

            GerarClasseBLL.validaDados(umaclasse);

            if (Erro.getErro())
            {
                MessageBox.Show(Erro.getMsg());
            }
            else
            {
                textBox3.Text = umaclasse.Processar();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;
        }
    }
    
}
