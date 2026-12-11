using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Cadastro
{
    public class BLLImagemNoticia : AbstractBLLTurbaModel<ImagemNoticia_Tb>
    {

        /// <summary>
        /// Método para obter todas as imagens por noticia
        /// </summary>
        /// <returns>Lista com as imagens por noticia</returns>
        /// Criado por Nadson Luiz em 05/09/2012
        public IList<ImagemNoticia_Tb> GetAllPorNoticia(int idNoticia)
        {
            return Context.ImagemNoticia_Tb
                .Where(p => p.IdNoticia == idNoticia)
                .OrderBy(p => p.NrOrdemImagem)
                .ToList();
        }

        public void DeletarImagemFromNoticia(int idNoticia, string imageName)
        {
            bool exists = Context.ImagemNoticia_Tb.AsQueryable()
                .Where(p => p.IdNoticia == idNoticia && p.DsPathImagem == imageName).Count() > 0;
            if (exists)
            {
                //Não sei como deletar um registro
                //Delete(idNoticia, imageName);
            }
        }

        public IList<ImagemNoticia_Tb> GetPrimeiraImagemPorNoticia(int idNoticia)
        {
            return Context.ImagemNoticia_Tb
                .Where(p => p.IdNoticia == idNoticia)
                .ToList();
        }
    }

    public class Imagem
    {
        public string path;
        public string nome;
        public Int32 id;
    }
}
