using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;        

namespace Turba.BLL.Cadastro
{
   public class BLLContato : AbstractBLLTurbaModel<Contato_Tb>
    {
        #region Construtores

        /// <summary>
        /// Contrutor padrão da classe
        /// </summary>
        public BLLContato() { }

        #endregion
    
        /// <summary>
        /// Realiza a inserção do registro passado
        /// </summary>
        /// <param name="pEntity">Entidade a ser persistida no banco de dados.</param>
        /// <param name="flagAtivo">Indicador se a entendida deve ser persistida com status ativo ou inativo.</param>

        public void Gravar(Contato_Tb pEntity, bool flagAtivo)
        {
            pEntity.DtCadastro = DateTime.Now;
            this.Gravar(pEntity);
        }
        //public IList<Contato_Tb> GetAssunto() 
        //{
        //    //return Context.UF_Tb.OrderBy(p => p.DsUF).ToList();
        //   // return Context.Contato_Tb.Where(p=> p.DsAssunto).ToList();
        //}
    }
}