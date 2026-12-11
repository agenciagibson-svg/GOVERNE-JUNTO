using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Turba.DAO;

namespace Turba.BLL.Cadastro
{
    public class BLLUsuarioPrefeitura : AbstractBLLTurbaModel<UsuarioPrefeitura_Tb>
    {
        #region Construtores

        /// <summary>
        /// Contrutor padrão da classe
        /// </summary>
        public BLLUsuarioPrefeitura() { }

        #endregion

        /// <summary>
        /// Realiza a inserção do registro passado
        /// </summary>
        /// <param name="pEntity">Entidade a ser persistida no banco de dados.</param>
        /// <param name="flagAtivo">Indicador se a entendida deve ser persistida com status ativo ou inativo.</param>

        public void Gravar(UsuarioPrefeitura_Tb pEntity, bool flagAtivo)
        {
            this.Gravar(pEntity);
        }

        public UsuarioPrefeitura_Tb BuscarUsuarioPrefeituraPorIDUsuario(int idUsuario)
        {
            var query = Context.UsuarioPrefeitura_Tb.AsQueryable();
            query = query.Where(p => p.IdUsuario == idUsuario);
            if (query.Count() > 0)
            {
                return query.ToList()[0];
            }
            return null;
        }

        public UsuarioPrefeitura_Tb BuscarUsuarioPorCidade(int idPrefeitura)
        {
            var query = Context.UsuarioPrefeitura_Tb.AsQueryable();
            query = query.Where(p => p.IdPrefeitura == idPrefeitura);
            if (query.Count() > 0)
            {
                return query.ToList()[0];
            }
            return null;
        }

        /// <summary>
        /// Recupera a quantidade de usuários de prefeitura
        /// </summary>
        /// <returns>a quantidade de usuários de prefeitura</returns>
        public int GetQuantityUsuariosPrefeitura()
        {
            return Context.UsuarioPrefeitura_Tb.Count();
        }

    }
}
