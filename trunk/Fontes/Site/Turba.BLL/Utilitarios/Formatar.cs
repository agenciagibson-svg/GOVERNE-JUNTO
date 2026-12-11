using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Turba.BLL.Utilitarios
{
    public static class Formatar
    {
        public static string FormatarCEP(int? nrCEP)
        {
            if (nrCEP == null)
                return "";
            else
                return nrCEP.Value.ToString("00000\\-000");
        }

        public static string FormatarCPF(string nrCPF)
        {
            if (string.IsNullOrWhiteSpace(nrCPF))
                return "";
            else
            {
                long valor;
                nrCPF = nrCPF.Replace(".", "").Replace("-", "");
                if (long.TryParse(nrCPF, out valor))
                    return valor.ToString("000\\.000\\.000\\-00");
                else
                    return "";
            }
        }

        public static string FormatarTelefone(string telefone)
        {
            if (string.IsNullOrWhiteSpace(telefone))
                return "";
            else
            {
                long valor;
                telefone = telefone.Replace("(", "").Replace(")", "").Replace("-", "");
                if (long.TryParse(telefone, out valor))
                    return valor.ToString().Length == 11 ? valor.ToString("\\(00\\)00000\\-0000") : valor.ToString("\\(00\\)0000\\-0000");
                else
                    return "";
            }
        }

        /// <summary>
        /// Formata a costante de acesso para criar o ratro de pão
        /// </summary>
        /// <param name="constanteAcesso">Constante de acesso</param>
        /// <returns>String no formato do rastro de pão</returns>
        /// Criado por Alan Lopes Melo em 20/07/2012
        public static string FormatarRastroPao(string constanteAcesso)
        {
            return constanteAcesso.Replace(@"\", " << ");
        }

        public static string FormatarTempoPorExtenso(TimeSpan? span)
        {
            if (span != null)
            {
                string result = "{0}:{1:00}";
                result = string.Format(result, (int)span.Value.TotalHours, Math.Abs(span.Value.Minutes));
                if (((int)span.Value.TotalHours) == 0 && span.Value.TotalHours < 0)
                    result = "-" + result;
                return result;
            }
            else
                return "";
        }

        public static string FormatarTamanhoArquivo(long tamanho)
        {
            string unidade = "bytes";
            double tam = tamanho;
            if (tam > 1024 * 0.9)
            {
                unidade = "Kb";
                tam /= 1024;
            }
            if (tam > 1024 * 0.9)
            {
                unidade = "Mb";
                tam /= 1024;
            }
            if (tam > 1024 * 0.9)
            {
                unidade = "Gb";
                tam /= 1024;
            }
            string resul;
            if (tam > 100)
                resul = tam.ToString("0");
            else if (tam > 10)
                resul = tam.ToString("0.0");
            else
                resul = tam.ToString("0.00");
            return resul + " " + unidade;
        }

        public static string RemoverFormatacao(string texto)
        {
            if (texto != null)
            {
                string caracteres = "()./- ";

                for (int i = 0; i < caracteres.Length; i++)
                {
                    texto = texto.Replace(caracteres[i].ToString(), "");
                }
            }
            return texto;
        }

        public static string RemoverCaracteresEspeciais(string texto)
        {
            char[] listaSubstituicao = "'\"!@#$%¨&*()_=+§{}[]ªº´`~^?/°:;.,<>|\\".ToCharArray();

            return string.Join("", texto.ToCharArray().Select(p => ((listaSubstituicao.Contains(p)) ? "" : p.ToString())).ToArray());
        }

        #region Mappings

        /// <summary>
        /// A string-to-string dictionary for mapping unicode text element keys to their
        /// equivalent ASCII text element values. 
        /// </summary>
        private static readonly IDictionary<string, string> UnicodeToAsciiConversions = new Dictionary<string, string>
        {
            { "ʼ", "'" }, { "‘", "'" }, { "–", "-" }, 
            { "‎", string.Empty }, { "¯", "_"}, { "—", "-"}, 

            { "á", "a" }, { "Á", "A" }, { "à", "a" }, { "À", "A" }, { "â", "a" }, { "Â", "A" }, { "ä", "a" }, { "Ä", "A" }, 
            { "ă", "a" }, { "Ă", "A" }, { "ā", "a" }, { "Ā", "A" }, { "ã", "a" }, { "Ã", "A" }, { "å", "a" }, { "Å", "A" }, 
            { "ầ", "a" }, { "Ầ", "A" }, { "ắ", "a" }, { "Ắ", "A" }, { "ằ", "a" }, { "Ằ", "A" }, { "ẵ", "a" }, { "Ẵ", "A" }, 
            { "ả", "a" }, { "Ả", "A" }, { "ạ", "a" }, { "Ạ", "A" }, { "ậ", "a" }, { "Ậ", "A" }, { "ấ", "a" }, { "Ấ", "A" }, 
            { "ą", "a" }, { "Ą", "A" }, 

            { "æ", "ae" }, { "Æ", "AE" }, { "ǣ", "ae" }, { "Ǣ", "AE" }, 
            { "ß", "b" }, { "þ", "b" }, { "Þ", "B" }, 

            { "ć", "c" }, { "Ć", "C" }, { "č", "c" }, { "Č", "C" }, { "ç", "c" }, { "Ç", "C" }, { "ĉ", "c" }, { "Ĉ", "C" }, 
            { "ċ", "c" }, { "Ċ", "C" },
            { "ḑ", "d" }, { "Ḑ", "D" }, { "đ", "d" }, { "Đ", "D" }, { "ð", "d" }, { "Ð", "D" }, { "ḍ", "d" }, { "Ḍ", "D" }, 
            { "ď", "d" }, { "Ď", "D" },

            { "é", "e" }, { "É", "E" }, { "è", "e" }, { "È", "E" }, { "ė", "e" }, { "Ė", "E" }, { "ê", "e" }, { "Ê", "E" }, 
            { "ë", "e" }, { "Ë", "E" }, { "ě", "e" }, { "Ě", "E" }, { "ĕ", "e" }, { "Ĕ", "E" }, { "ē", "e" }, { "Ē", "E" }, 
            { "ę", "e" }, { "Ę", "E" }, { "ế", "e" }, { "Ế", "E" }, { "ề", "e" }, { "Ề", "E" }, { "ệ", "e" }, { "Ệ", "E" }, 
            { "ǝ", "e" }, { "Ǝ", "E" }, { "ə", "e" }, { "Ə", "E" }, { "ể", "e" }, { "Ể", "E" }, { "ễ", "e" }, { "Ễ", "E" }, 
            { "ẹ̀", "e" }, { "Ẹ̀", "E" }, { "ɛ́", "e" }, { "ɛ", "e" }, { "Ɛ", "E" }, 

            { "ğ", "g" }, { "Ğ", "G" }, { "ĝ", "g" }, { "Ĝ", "G" }, { "ġ", "g" }, { "Ġ", "G" }, { "ģ", "g" }, { "Ģ", "G" }, 
            { "ḩ", "h" }, { "Ḩ", "H" }, { "ħ", "h" }, { "Ħ", "H" }, { "ḥ", "h" }, { "Ḥ", "H" }, { "ĥ", "h" }, { "Ĥ", "H" }, 
            { "ẖ", "h" }, { "H̱", "H" }, { "h̲", "h" }, { "H̲", "H" },

            { "ı", "i" }, { "ı".ToUpper(), "I" }, { "í", "i" }, { "Í", "I" }, { "ì", "i" }, { "Ì", "I" }, { "İ".ToLower(), "i" }, { "İ", "I" }, 
            { "î", "i" }, { "Î", "I" }, { "ï", "i" }, { "Ï", "I" }, { "ĭ", "i" }, { "Ĭ", "I" }, { "ī", "i" }, { "Ī", "I" }, 
            { "ĩ", "i" }, { "Ĩ", "I" }, { "ỉ", "i" }, { "Ỉ", "I" }, { "ị", "i" }, { "Ị", "I" }, 
            { "ķ", "k" }, { "Ķ", "K" }, 
            { "ļ", "l" }, { "Ļ", "L" }, { "ł", "l" }, { "Ł", "L" }, { "ľ", "l" }, { "Ľ", "L" }, 
            { "ň", "n" }, { "Ň", "N" }, { "ñ", "n" }, { "Ñ", "N" }, { "ń", "n" }, { "Ń", "N" }, { "ŋ", "n" }, { "Ŋ", "N" }, 
            { "ņ", "n" }, { "Ņ", "N" }, 

            { "ó", "o" }, { "Ó", "O" }, { "ò", "o" }, { "Ò", "O" }, { "ô", "o" }, { "Ô", "O" }, { "ö", "o" }, { "Ö", "O" }, 
            { "ŏ", "o" }, { "Ŏ", "O" }, { "ō", "o" }, { "Ō", "O" }, { "õ", "o" }, { "Õ", "O" }, { "ő", "o" }, { "Ő", "O" }, 
            { "ố", "o" }, { "Ố", "O" }, { "ồ", "o" }, { "Ồ", "O" }, { "ø", "o" }, { "Ø", "O" }, { "ơ", "o" }, { "Ơ", "O" }, 
            { "ọ", "o" }, { "Ọ", "O" }, { "ớ", "o" }, { "Ớ", "O" }, { "ộ", "o" }, { "Ộ", "O" }, { "ɔ", "o" }, { "Ɔ", "O" }, 
            { "ɔ́", "o" }, { "Ɔ́", "O" }, { "ổ", "o" }, { "Ổ", "O" }, { "ỏ", "o" }, { "Ỏ", "O" }, 

            { "œ", "oe" }, { "Œ", "OE" }, { "œ̆", "oe" }, { "Œ̆", "OE" }, 

            { "ř", "r" }, { "Ř", "R" }, 
            { "ś", "s" }, { "Ś", "S" }, { "š", "s" }, { "Š", "S" }, { "ş", "s" }, { "Ş", "S" }, { "ṣ", "s" }, { "Ṣ", "S" }, 
            { "ŝ", "s" }, { "Ŝ", "S" }, { "ș", "s" }, { "s̲", "s" }, { "S̲", "S" }, 
            { "ţ", "t" }, { "Ţ", "T" }, { "ṭ", "t" }, { "Ṭ", "T" }, { "ŧ", "t" }, { "Ŧ", "T" }, { "ț", "t" }, { "ť", "t" }, { "Ť", "T" }, 

            { "ú", "u" }, { "Ú", "U" }, { "ù", "u" }, { "Ù", "U" }, { "ü", "u" }, { "Ü", "U" }, { "ŭ", "u" }, { "Ŭ", "U" }, 
            { "ū", "u" }, { "Ū", "U" }, { "ũ", "u" }, { "Ũ", "U" }, { "ų", "u" }, { "Ų", "U" }, { "ủ", "u" }, { "Ủ", "U" }, 
            { "ư", "u" }, { "Ư", "U" }, { "ừ", "u" }, { "Ừ", "U" }, { "û", "u" }, { "Û", "U" }, { "ự", "u" }, { "Ự", "U" }, 
            { "ů", "u" }, { "Ů", "U" }, { "ụ", "u" }, { "Ụ", "U" }, { "ṳ", "u" }, { "Ṳ", "U" }, { "ứ", "u" }, { "Ứ", "U" }, 
            { "ŵ", "w" }, { "Ŵ", "W" }, 
            { "ý", "y" }, { "Ý", "Y" }, { "ỹ", "y" }, { "Ỹ", "Y" }, { "ỳ", "y" }, { "Ỳ", "Y" }, 
            { "ź", "z" }, { "Ź", "Z" }, { "ž", "z" }, { "Ž", "Z" }, { "z̄", "z" }, { "Z̄", "Z" }, { "z̧", "z" }, { "Z̧", "Z" }, 
            { "ż", "z" }, { "Ż", "Z" }, { "ẕ", "z" }, { "Ẕ", "Z" }, 

        };

        #endregion

        #region Conversion

        public static string ConvertToAscii(this string unicodeText)
        {
            if (string.IsNullOrWhiteSpace(unicodeText))
                return unicodeText;

            var asciiBuilder = new StringBuilder(unicodeText);
            foreach (var conversion in UnicodeToAsciiConversions)
            {
                if (unicodeText.Contains(conversion.Key))
                {
                    asciiBuilder.Replace(conversion.Key, conversion.Value);
                }
            }
            asciiBuilder.Replace("·", string.Empty);
            asciiBuilder.Replace("‎", string.Empty);
            var utf8Encoding = new UTF8Encoding();
            var asciiEncoding = new ASCIIEncoding();
            var convertedToAsciiPass1 = asciiBuilder.ToString();
            var utfBytes = utf8Encoding.GetBytes(convertedToAsciiPass1);
            if (utfBytes.Contains((byte)204) && utfBytes.Contains((byte)129))
            {
                var utfList = utfBytes.ToList();
                while (utfList[utfList.IndexOf(204) + 1] == 129)
                {
                    utfList.RemoveAt(utfList.IndexOf(204) + 1);
                    utfList.RemoveAt(utfList.IndexOf(204));
                }
                utfBytes = utfList.ToArray();
            }
            var asciiBytes = Encoding.Convert(utf8Encoding, asciiEncoding, utfBytes);
            var convertedToAsciiPass2 = asciiEncoding.GetString(asciiBytes);
            return convertedToAsciiPass2;
        }

        #endregion

        public static string GerarUrlAmigavel(System.Data.Objects.DataClasses.EntityObject objeto)
        {
            int codigo = 0;
            char tipo = ' ';
            string titulo = "";

            if (objeto is DAO.Noticia_Tb)
            {
                DAO.Noticia_Tb noticiaTb = (DAO.Noticia_Tb)objeto;
                codigo = noticiaTb.IdNoticia;
                tipo = 'n';
                titulo = noticiaTb.DsTituloNoticia;
            }
            else if (objeto is DAO.Usuario_Tb)
            {
                DAO.Usuario_Tb usuarioTb = (DAO.Usuario_Tb)objeto;
                codigo = usuarioTb.IdUsuario;
                tipo = 'u';
                titulo = usuarioTb.DsNome;
            }
            else if (objeto is DAO.UsuarioPolitico_Tb)
            {
                DAO.UsuarioPolitico_Tb usuario = (DAO.UsuarioPolitico_Tb)objeto;
                titulo = (usuario.FlTipoPolitico == "V" ? "Vereador" : "Deputado");
                titulo += " " + usuario.Usuario_Tb.DsNome + " " + usuario.PartidoPolitico_Tb.DsSigla;

                if (usuario.Prefeitura_Tb != null)
                {
                    if (usuario.Prefeitura_Tb.Cidade_Tb != null)
                    {
                        titulo += "  " + usuario.Prefeitura_Tb.Cidade_Tb.DsNome;
                        if (usuario.Prefeitura_Tb.Cidade_Tb.UF_Tb != null)
                        {
                            titulo += " " + usuario.Cidade_Tb.UF_Tb.DsUF;
                        }
                    }
                }

                tipo = 'p';
                codigo = usuario.IdUsuarioPolitico;
            }
            else if (objeto is DAO.Solicitacao_Tb)
            {
                DAO.Solicitacao_Tb solicitacaoTb = (DAO.Solicitacao_Tb)objeto;
                codigo = solicitacaoTb.IdSolicitacao;
                tipo = 's';
                List<string> palavras = new List<string>();
                palavras.Add(solicitacaoTb.IdSolicitacao.ToString() + "s");
                palavras.Add(solicitacaoTb.Cidade_Tb.UF_Tb.CdUF);
                palavras.Add(solicitacaoTb.Cidade_Tb.DsNome);
                if (solicitacaoTb.Bairro_Tb != null)
                    palavras.Add(solicitacaoTb.Bairro_Tb.DsNome);
                palavras.Add(solicitacaoTb.TipoSolicitacao_Tb.Segmento_Tb.DsSegmento);
                palavras.Add(solicitacaoTb.TipoSolicitacao_Tb.DsTipoSolicitacao);
                palavras.Add(solicitacaoTb.DsTituloSolicitacao);
                return RemoverCaracteresEspeciais(String.Join("-", palavras.ToArray())).ConvertToAscii().Replace(" ", "-") + ".aspx";
            }
            else
                throw new Exception("Tipo de objeto \"" + objeto.GetType().Name + "\" não implementado para url amigável.");

            titulo = RemoverCaracteresEspeciais(titulo.Replace(" ", "-").ConvertToAscii());
            if (titulo.Length > 100)
                titulo = titulo.Substring(0, 100);

            return string.Format("{0}{1}-{2}.aspx", codigo, tipo, titulo);
        }
    }
}
