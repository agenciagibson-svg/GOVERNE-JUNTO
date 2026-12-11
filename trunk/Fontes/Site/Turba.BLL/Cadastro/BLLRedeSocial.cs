using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Cadastro
{

    public enum ERedeSocial
    {
        Facebook,
        Orkut,
        Twitter,
        Youtube,
        Myspace,
        Linkedin,
        Instagram,
        GooglePlus
    }

    public class BLLRedeSocial : AbstractBLLTurbaModel<RedeSocialPolitico_Tb>
    {
        public IList<RedeSocial> GetRedesSociaisPorPolitico(int idPolitico)
        {
            IList<RedeSocialPolitico_Tb> redesBanco = this.Context.RedeSocialPolitico_Tb.Where(p => p.IdUsuarioPolitico == idPolitico && p.UsuarioPolitico_Tb.Usuario_Tb.DtDesativacao == null).ToList();
            IList<RedeSocial> redesDao = new List<RedeSocial>();
            foreach (RedeSocialPolitico_Tb rede in redesBanco)
            {
                RedeSocial rs = new RedeSocial();
                switch (rede.FlTipoRedeSocial)
                {
                    case "T":
                        rs.Icone = "Twitter.png";
                        rs.Nome = "Twitter";
                        break;
                    case "F":
                        rs.Icone = "Facebook.png";
                        rs.Nome = "Facebook";
                        break;
                    case "M":
                        rs.Icone = "MySpace.png";
                        rs.Nome = "My Space";
                        break;
                    case "G":
                        rs.Icone = "Google.png";
                        rs.Nome = "Google";
                        break;
                    case "O":
                        rs.Icone = "Orkut.png";
                        rs.Nome = "Orkut";
                        break;
                    case "L":
                        rs.Icone = "Linkedin.png";
                        rs.Nome = "Linkedin";
                        break;
                    case "I":
                        rs.Icone = "Instagram.png";
                        rs.Nome = "Instagram";
                        break;
                }
                rs.UrlPerfil = rede.DsUrlPerfil;
                redesDao.Add(rs);
            }
            return redesDao.Count > 0 ? redesDao : null;
        }
    }
}