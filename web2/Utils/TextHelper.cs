using System.Globalization;
using System.Text.RegularExpressions;
using System.Text;

namespace web2.Utils
{
    public static class TextHelper
    {
        /// <summary>
        /// Remove acentos de uma string e converte todo o texto para maiúsculas.
        /// </summary>
        /// <param name="input">Texto de entrada.</param>
        /// <returns>Texto sem acentos e em maiúsculas.</returns>
        public static string RemoverAcentosEMaiusculas(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            // Normaliza a string para decompor caracteres acentuados
            string normalized = input.Normalize(NormalizationForm.FormD);

            // Filtra os caracteres não acentuados e converte para maiúsculas
            StringBuilder sb = new StringBuilder();
            foreach (char c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(char.ToUpper(c));
                }
            }

            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        /// <summary>
        /// Remove todos os caracteres de uma string, deixando apenas os números.
        /// </summary>
        /// <param name="input">Texto de entrada.</param>
        /// <returns>String contendo apenas números.</returns>
        public static string ManterApenasNumeros(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            // Usa expressão regular para remover tudo que não for dígito
            return Regex.Replace(input, @"[^\d]", "");
        }

        public static bool ValidarCpf(string cpf)
        {
            // Remove caracteres não numéricos
            cpf = new string(cpf.Where(char.IsDigit).ToArray());

            // Verifica se o CPF possui 11 dígitos
            if (cpf.Length != 11)
                return false;

            // Verifica se todos os dígitos são iguais (ex.: 111.111.111-11)
            if (cpf.Distinct().Count() == 1)
                return false;

            // Calcula o primeiro dígito verificador
            int soma = 0;
            for (int i = 0; i < 9; i++)
                soma += (10 - i) * (cpf[i] - '0');

            int resto = soma % 11;
            int primeiroDigitoVerificador = (resto < 2) ? 0 : 11 - resto;

            // Calcula o segundo dígito verificador
            soma = 0;
            for (int i = 0; i < 10; i++)
                soma += (11 - i) * (cpf[i] - '0');

            resto = soma % 11;
            int segundoDigitoVerificador = (resto < 2) ? 0 : 11 - resto;

            // Verifica se os dígitos calculados conferem com os dígitos informados
            return cpf[9] - '0' == primeiroDigitoVerificador &&
                   cpf[10] - '0' == segundoDigitoVerificador;
        }

    }
}
