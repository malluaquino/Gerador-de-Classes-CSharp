using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio01
{
   
        internal class Propriedade
        {
            private string nome;
            private string tipo;

            public void setNome(string _nome) { nome = _nome; }
            public string getNome() { return nome; }

            public void setTipo(string _tipo) { tipo = _tipo; }
            public string getTipo() { return tipo; }

            
            public override string ToString()
            {
                return $"{nome} : {tipo}";
            }
        }
    
}
