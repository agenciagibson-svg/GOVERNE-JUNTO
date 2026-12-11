using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace Turba.BLL.Utilitarios
{
    public class SiteMap
    {
        private XDocument doc;
        private XElement root;
        private XNamespace name = "http://www.sitemaps.org/schemas/sitemap/0.9";
        public SiteMap()
        {
            doc = new XDocument(new XDeclaration("1.0", "UTF-8", "no"));
            root = new XElement(name + "urlset");
            root.Add(new XElement(name + "url",
                    new XElement(name + "loc", BLL.Constantes.AppSettings.URLAcessoSite),
                    new XElement(name + "lastmod", DateTime.Now.ToString("yyyy-MM-dd")),
                    new XElement(name + "changefreq", "daily"),
                    new XElement(name + "priority", "1.0")
                ));
            doc.Add(root);
        }

        public void Add(IList<Turba.DAO.Usuario_Tb> usuarios)
        {
            foreach (Turba.DAO.Usuario_Tb usuario in usuarios)
            {
                root.Add(new XElement(name + "url",
                    new XElement(name + "loc", BLL.Constantes.AppSettings.URLAcessoSite + usuario.DsUrlAmigavel),
                    new XElement(name + "lastmod", DateTime.Now.ToString("yyyy-MM-dd")),
                    new XElement(name + "changefreq", "daily"),
                    new XElement(name + "priority", "0.5")
                ));
            }
        }

        public void Add(IList<Turba.DAO.Solicitacao_Tb> solicitacoes)
        {
            foreach (Turba.DAO.Solicitacao_Tb solicitacao in solicitacoes)
            {
                root.Add(new XElement(name + "url",
                    new XElement(name + "loc", BLL.Constantes.AppSettings.URLAcessoSite + solicitacao.DsUrlAmigavel),
                    new XElement(name + "lastmod", DateTime.Now.ToString("yyyy-MM-dd")),
                    new XElement(name + "changefreq", "daily"),
                    new XElement(name + "priority", "0.5")
                ));
            }
        }

        public void Add(IList<Turba.DAO.Noticia_Tb> noticias)
        {
            foreach (Turba.DAO.Noticia_Tb noticia in noticias)
            {
                root.Add(new XElement(name + "url",
                    new XElement(name + "loc", BLL.Constantes.AppSettings.URLAcessoSite + noticia.DsUrlAmigavel),
                    new XElement(name + "lastmod", DateTime.Now.ToString("yyyy-MM-dd")),
                    new XElement(name + "changefreq", "daily"),
                    new XElement(name + "priority", "0.2")
                ));
            }
        }

        public void Generate(string path)
        {
            doc.Save(path);
        }

        public string GetXml()
        {
            return doc.ToString();
        }
    }
}
