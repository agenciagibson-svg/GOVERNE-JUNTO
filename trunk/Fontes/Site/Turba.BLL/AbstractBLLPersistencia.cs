 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using System.Data.Objects.DataClasses;

namespace Turba.BLL
{
    public abstract class AbstractBLLPersistencia<TObjectContext, TEntityObject> : AbstractBLLContexto<TObjectContext>
        where TObjectContext : ObjectContext, new()
        where TEntityObject : EntityObject, IEntityWithKey, new()
    {
        public AbstractBLLPersistencia() { }

        /// <summary>
        /// Busca um objeto da classe com base na chave da tabela, que deve ser única.
        /// </summary>
        /// <param name="idTipoUsuario">Chave do objeto a ser localizado.</param>
        /// <returns>O objeto encontrado, ou null caso não seja encontrado nenhum.</returns>
        /// Criado por Alan Lopes Melo em 20/07/2012
        public TEntityObject GetById(int chave)
        {

            var set = this.Context.CreateObjectSet<TEntityObject>().EntitySet;
            var pk = set.ElementType.KeyMembers[0];
            System.Data.EntityKey entityKey = new System.Data.EntityKey(set.EntityContainer.Name + "." + set.Name, pk.Name, chave);
            return (TEntityObject)this.Context.GetObjectByKey(entityKey);


        }


        /// Busca um objeto da classe com base na chave da tabela, que deve ser única.
        /// </summary>
        /// <param name="idTipoUsuario">Chave do objeto a ser localizado.</param>
        /// <returns>O objeto encontrado, ou null caso não seja encontrado nenhum.</returns>
        /// Criado por Alan Lopes Melo em 20/07/2012
        public TEntityObject GetById(string chave)
        {
            var set = this.Context.CreateObjectSet<TEntityObject>().EntitySet;
            var pk = set.ElementType.KeyMembers[0];
            System.Data.EntityKey entityKey = new System.Data.EntityKey(set.EntityContainer.Name + "." + set.Name, pk.Name, chave);
            return (TEntityObject)this.Context.GetObjectByKey(entityKey);
        }

        public virtual void Gravar(TEntityObject pEntity)
        {
            Gravar(pEntity, null);
        }

        public virtual void Gravar(TEntityObject pEntity, bool? flagAtivo)
        {
            switch (pEntity.EntityState)
            {
                case System.Data.EntityState.Detached:
                case System.Data.EntityState.Added:
                    this.Add(pEntity, flagAtivo);
                    break;
                case System.Data.EntityState.Modified:
                    this.Update(pEntity, flagAtivo);
                    break;
                case System.Data.EntityState.Deleted:
                    this.Delete(pEntity);
                    break;
                case System.Data.EntityState.Unchanged:
                    if (this.ControlaTransacao)
                        this.Update(pEntity);
                    break;
            }
        }

        public virtual void Add(TEntityObject pEntity)
        {
            Add(pEntity, null);
        }

        public virtual void Add(TEntityObject pEntity, bool? flagAtivo)
        {
            DAO.IControlaAlteracao controlaAlteracao = pEntity as DAO.IControlaAlteracao;
            if (controlaAlteracao != null)
            {
                controlaAlteracao.DtCadastro = DateTime.Now;
                if (BLL.Autenticacao.Usuario.UsuarioAtual != null)
                    controlaAlteracao.IdUsuarioCadastro = BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario;

                if (flagAtivo != null)
                {
                    if (flagAtivo.Value)
                    {
                        controlaAlteracao.IdUsuarioDesativacao = null;
                        controlaAlteracao.DtDesativacao = null;
                    }
                    else if (controlaAlteracao.IdUsuarioDesativacao == null)
                    {
                        controlaAlteracao.IdUsuarioDesativacao = BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario;
                        controlaAlteracao.DtDesativacao = DateTime.Now;
                    }
                }
            }

            Context.AddObject(pEntity.GetType().Name, pEntity);
            if (ControlaTransacao && SaveChangesAutomatico)
                Context.SaveChanges();
        }

        public virtual void Update(TEntityObject pEntity)
        {
            Update(pEntity, null);
        }

        public virtual void Update(TEntityObject pEntity, bool? flagAtivo)
        {
            DAO.IControlaAlteracao controlaAlteracao = pEntity as DAO.IControlaAlteracao;
            if (controlaAlteracao != null)
            {
                controlaAlteracao.DtCadastro = DateTime.Now;
                if (BLL.Autenticacao.Usuario.UsuarioAtual != null)
                    controlaAlteracao.IdUsuarioCadastro = BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario;

                if (flagAtivo != null)
                {
                    if (flagAtivo.Value)
                    {
                        controlaAlteracao.IdUsuarioDesativacao = null;
                        controlaAlteracao.DtDesativacao = null;
                    }
                    else if (controlaAlteracao.IdUsuarioDesativacao == null)
                    {
                        if (BLL.Autenticacao.Usuario.UsuarioAtual != null)
                            controlaAlteracao.IdUsuarioDesativacao = BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario;
                        controlaAlteracao.DtDesativacao = DateTime.Now;
                    }
                }
            }

            Context.ApplyCurrentValues<TEntityObject>(pEntity.GetType().Name, pEntity);
            if (ControlaTransacao && SaveChangesAutomatico)
                Context.SaveChanges();
        }

        public virtual void TryDelete(TEntityObject pEntity)
        {
            if (!this.ControlaTransacao)
                throw new Exception("Esse método somente deve ser utilizado para a BLL que controla a transação.");
            try
            {
                Context.DeleteObject(pEntity);
                if (ControlaTransacao && SaveChangesAutomatico)
                    Context.SaveChanges();
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null && ex.InnerException is System.Data.SqlClient.SqlException &&
                    ((System.Data.SqlClient.SqlException)(ex.InnerException)).Number == (int)Constantes.ErrorCode.ExceptionCode.errorForeingKey)
                {
                    DAO.IControlaAlteracao controlaAlteracao = pEntity as DAO.IControlaAlteracao;
                    if (controlaAlteracao != null)
                    {
                        this.ReciclarContext();
                        controlaAlteracao = GetById((int)pEntity.EntityKey.EntityKeyValues[0].Value) as DAO.IControlaAlteracao;

                        controlaAlteracao.DtAlteracao = DateTime.Now;
                        controlaAlteracao.IdUsuarioAlteracao = BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario;
                        controlaAlteracao.DtDesativacao = DateTime.Now;
                        controlaAlteracao.IdUsuarioDesativacao = BLL.Autenticacao.Usuario.UsuarioAtual.IdUsuario;
                        this.Update(pEntity);
                    }
                    else throw;

                }
                else throw;
            }

        }

        public virtual void Delete(TEntityObject pEntity)
        {
            Context.DeleteObject(pEntity);
            if (ControlaTransacao && SaveChangesAutomatico)
                Context.SaveChanges();
        }

        public virtual void DeleteRange(IList<TEntityObject> listEntity)
        {
            bool saveChangesAutomaticoTemp = SaveChangesAutomatico;
            SaveChangesAutomatico = false;

            foreach (TEntityObject entity in listEntity)
                this.Delete(entity);

            SaveChangesAutomatico = saveChangesAutomaticoTemp;

            if (ControlaTransacao && SaveChangesAutomatico)
                Context.SaveChanges();
        }

        public virtual void GravarRange(IList<TEntityObject> listEntity)
        {
            bool saveChangesAutomaticoTemp = SaveChangesAutomatico;
            SaveChangesAutomatico = false;

            foreach (TEntityObject entity in listEntity)
                this.Gravar(entity);

            SaveChangesAutomatico = saveChangesAutomaticoTemp;

            if (ControlaTransacao && SaveChangesAutomatico)
                Context.SaveChanges();
        }

        public virtual TEntityObject Detach(TEntityObject pEntity)
        {
            Context.ContextOptions.LazyLoadingEnabled = false;
            Context.Detach(pEntity);
            return pEntity;
        }

        public virtual IList<TEntityObject> DetachRange(IList<TEntityObject> listEntity)
        {
            foreach (TEntityObject entity in listEntity)
                Context.Detach(entity);
            return listEntity;
        }
    }
}
