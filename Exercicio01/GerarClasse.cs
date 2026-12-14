using System;
using System.Collections.Generic;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;


    namespace Exercicio01
    {
        internal class GerarClasse
        {
            private string nomeClasseOriginal;
            private List<Propriedade> propriedades = new List<Propriedade>();

            public void setNomeClasse(string _nomeClasseOriginal) { nomeClasseOriginal = _nomeClasseOriginal; }
            public string getNomeClasse() { return nomeClasseOriginal; }

            public void setPropriedades(List<Propriedade> _propriedades) { propriedades = _propriedades; }
            public List<Propriedade> getPropriedades() { return propriedades; }

            public string Processar()
            {
                StringBuilder sb = new StringBuilder();
                string nomeClasse = char.ToUpper(nomeClasseOriginal[0]) + nomeClasseOriginal.Substring(1).ToLower();

                sb.AppendLine($"public class {nomeClasse}");
                sb.AppendLine("{");

                // 1. Declarar atributos com o TIPO ESCOLHIDO
                foreach (Propriedade prop in propriedades)
                {
                    string nomeVar = prop.getNome().ToLower();
                    string tipoVar = prop.getTipo();

                    sb.AppendLine($"    private {tipoVar} {nomeVar};");
                }

                sb.AppendLine();

                // 2. Declarar Métodos Set e Get com o TIPO ESCOLHIDO
                foreach (Propriedade prop in propriedades)
                {
                    string nomeFormatado = char.ToUpper(prop.getNome()[0]) + prop.getNome().Substring(1).ToLower();
                    string nomeVar = prop.getNome().ToLower();
                    string tipoVar = prop.getTipo();

                    // Set
                    sb.AppendLine($"    public void set{nomeFormatado}({tipoVar} _{nomeVar}) {{ {nomeVar} = _{nomeVar}; }}");

                    // Get
                    sb.AppendLine($"    public {tipoVar} get{nomeFormatado}() {{ return {nomeVar}; }}");

                    sb.AppendLine();
                }

                sb.AppendLine("}");
                return sb.ToString();
            }
        }
    
    }
    

