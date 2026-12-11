using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Turba.BLL.Utilitarios
{
    public static class Validacao
    {
        public static bool ValidarCPF(string cpf)
        {
            if (cpf.Replace(".", "").Replace("-", "").Length != 11)
                return false;
            long numero = Convert.ToInt64(cpf.Replace(".", "").Replace("-", ""));
            long baseNumero = (numero / 100);

            int digitos = DigitoVerificadorCpf(baseNumero);

            // Valida dígitos verificadores
            if (numero != baseNumero * 100 + digitos) return false;

            /* Não serão considerados válidos os seguintes CPF:
            * 000.000.000-00, 111.111.111-11, 222.222.222-22, 333.333.333-33, 444.444.444-44,
            * 555.555.555-55, 666.666.666-66, 777.777.777-77, 888.888.888-88, 999.999.999-99.
            */
            bool algUnico = true;
            string sNumero = numero.ToString("00000000000");
            for (int i = 1; algUnico && i < sNumero.Length; i++)
            {
                algUnico = (sNumero[i - 1] == sNumero[i]);
            }
            return (!algUnico);
        }

        private static int DigitoVerificadorCpf(long baseNumero)
        {
            int k, soma, dv;
            string calculado = baseNumero.ToString();
            int result = 0;

            for (int j = 1; j >= 0; j--)
            {
                k = 2;
                soma = 0;
                for (int i = calculado.Length - 1; i >= 0; i--)
                {
                    soma += Convert.ToInt32(calculado[i].ToString()) * k;
                    k++;
                }
                dv = 11 - soma % 11;
                if (dv > 9) dv = 0;
                calculado += dv.ToString();
                result += dv * (int)Math.Pow(10, j);
            }

            return result;
        }

        public static bool ValidarEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;
            
            string regexEmail = @"\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*";
            Regex regex = new Regex(regexEmail, RegexOptions.Compiled);
            return regex.IsMatch(email);
        }


        public static bool ValidarSenhaValida(string nome, string senha)
        {
            if (senha.ToLower() == nome.ToLower())
                return false;
            return System.Text.RegularExpressions.Regex.Match(senha, "[A-Za-z]").Length > 0 && System.Text.RegularExpressions.Regex.Match(senha, "[0-9]").Length > 0;
        }
    }
}
