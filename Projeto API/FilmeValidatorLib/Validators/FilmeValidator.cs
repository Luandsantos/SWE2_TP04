using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FilmeValidatorLib.Validators
{
    public static class FilmeValidator
    {
        public static bool IsNomeValido(string nome)
        {
            return !string.IsNullOrWhiteSpace(nome) && nome.Length >= 1;
        }

        public static bool IsLancamentoValido(int ano)
        {
            return ano >= 1900 && ano <= DateTime.Now.Year;
        }

        public static bool IsSinopseValida(string sinopse)
        {
            return !string.IsNullOrWhiteSpace(sinopse) && sinopse.Length >= 1;
        }

        public static List<string> ValidarFilme(string nome, int lancamento, string sinopse)
        {
            var erros = new List<string>();

            if (!IsNomeValido(nome))
                erros.Add("Nome do filme deve ter ao menos 1 caractere.");

            if (!IsLancamentoValido(lancamento))
                erros.Add($"Ano de lançamento deve ter 4 dígitos e estar entre 1900 e {DateTime.Now.Year}.");

            if (!IsSinopseValida(sinopse))
                erros.Add("A sinopse deve ter ao menos 1 caractere.");

            return erros;
        }
    }
}
