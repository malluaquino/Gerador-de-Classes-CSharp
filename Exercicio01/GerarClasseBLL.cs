using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio01
{
    using System;
    using System.Collections.Generic;

    namespace Exercicio01
    {
        internal class GerarClasseBLL
        {
            public static void validaDados(GerarClasse gerador)
            {
                Erro.setErro(false);
                string nmClasse = gerador.getNomeClasse();
                List<Propriedade> listPropriedades = gerador.getPropriedades();

                // Validação da Classe
                if (string.IsNullOrWhiteSpace(nmClasse))
                {
                    Erro.setMsg("O nome da classe é de preenchimento obrigatório!");
                    return;
                }

                if (!char.IsLetter(nmClasse[0]) && nmClasse[0] != '_')
                {
                    Erro.setMsg("O nome da classe não pode começar com número!");
                    return;
                }

                // Valida Lista
                if (listPropriedades == null || listPropriedades.Count == 0)
                {
                    Erro.setMsg("A lista de propriedades não pode estar vazia!");
                    return;
                }

                // Valida Cada Propriedade
                foreach (Propriedade prop in listPropriedades)
                {
                    string nomeProp = prop.getNome();

                    if (string.IsNullOrWhiteSpace(nomeProp))
                    {
                        Erro.setMsg("Existe uma propriedade com nome vazio!");
                        return;
                    }

                    if (!char.IsLetter(nomeProp[0]) && nomeProp[0] != '_')
                    {
                        Erro.setMsg($"A propriedade '{nomeProp}' não pode começar com número!");
                        return;
                    }

                    foreach (char c in nomeProp)
                    {
                        if (!char.IsLetterOrDigit(c) && c != '_')
                        {
                            Erro.setMsg($"A propriedade '{nomeProp}' contém caracteres inválidos!");
                            return;
                        }
                    }
                }
            }
        }
    }
}
