using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects;
using System.Data.Objects.DataClasses;

namespace Turba.BLL
{
     public abstract class AbstractBLLContexto<TObjectContext> : IDisposable
        where TObjectContext : ObjectContext, new()
    {
        private bool controlaTransacao = true;
        protected bool SaveChangesAutomatico { get; set; }
        private TObjectContext context;
        private IList<AbstractBLLContexto<TObjectContext>> bllDependentes;
        protected AbstractBLLContexto<TObjectContext> BLLPai { get; set; }
        private bool disposed = false;

        protected TObjectContext Context
        {
            get
            {
                if(disposed)
                    throw new ObjectDisposedException(this.GetType().FullName);
                return context;
            }
            set
            {
                if(disposed)
                    throw new ObjectDisposedException(this.GetType().FullName);
                controlaTransacao = false;
                bllDependentes = null;
                this.context = value;
            }
        }

        protected bool ControlaTransacao
        {
            get
            {
                if(disposed)
                    throw new ObjectDisposedException(this.GetType().FullName);
                return controlaTransacao;
            }
        }

        public AbstractBLLContexto()
        {
            this.context = new TObjectContext();
            controlaTransacao = true;
            SaveChangesAutomatico = true;
            bllDependentes = new List<AbstractBLLContexto<TObjectContext>>();
        }

        protected void ReciclarContext()
        {
                if(disposed)
                    throw new ObjectDisposedException(this.GetType().FullName);
            if (controlaTransacao)
            {
                this.context = new TObjectContext();
                for (int i = 0; i < bllDependentes.Count; i++)
                    bllDependentes[i].Context = this.context;
            }
        }

        public T CriarObjetoNoMesmoContexto<T>() where T : AbstractBLLContexto<TObjectContext>, new()
        {
            if (disposed)
                throw new ObjectDisposedException(this.GetType().FullName);
            IList<AbstractBLLContexto<TObjectContext>> bllDependentes = null;
            T obj = null;
            if (this.bllDependentes != null)
                bllDependentes = this.bllDependentes;
            else
                bllDependentes = this.BLLPai.bllDependentes;

            obj = (T)bllDependentes.Where(p => p.GetType() == typeof(T)).FirstOrDefault();

            if (obj == null)
            {
                obj = new T();
                obj.Context = this.Context;
                obj.BLLPai = this;
                obj.bllDependentes = null;
                bllDependentes.Add(obj);
            }
            return obj;
        }


        // Implement IDisposable.
        // Do not make this method virtual.
        // A derived class should not be able to override this method.
        public void Dispose()
        {
            Dispose(true);
            // This object will be cleaned up by the Dispose method.
            // Therefore, you should call GC.SupressFinalize to
            // take this object off the finalization queue
            // and prevent finalization code for this object
            // from executing a second time.
            GC.SuppressFinalize(this);
        }

        // Dispose(bool disposing) executes in two distinct scenarios.
        // If disposing equals true, the method has been called directly
        // or indirectly by a user's code. Managed and unmanaged resources
        // can be disposed.
        // If disposing equals false, the method has been called by the
        // runtime from inside the finalizer and you should not reference
        // other objects. Only unmanaged resources can be disposed.
        protected virtual void Dispose(bool disposing)
        {
            // Check to see if Dispose has already been called.
            if(!this.disposed)
            {
                // If disposing equals true, dispose all managed
                // and unmanaged resources.
                if(disposing)
                {
                    if(this.BLLPai != null)
                        this.BLLPai.Dispose();
                    this.BLLPai = null;
                    if(this.bllDependentes != null)
                        for(int i=0; i<this.bllDependentes.Count; i++)
                            this.bllDependentes[i].BLLPai = null;
                    this.bllDependentes = null;

                    // Dispose managed resources.
                    this.context.Dispose();
                }

                // Note disposing has been done.
                disposed = true;
            }
        }

        // Use C# destructor syntax for finalization code.
        // This destructor will run only if the Dispose method
        // does not get called.
        // It gives your base class the opportunity to finalize.
        // Do not provide destructors in types derived from this class.
        ~AbstractBLLContexto()
        {
            // Do not re-create Dispose clean-up code here.
            // Calling Dispose(false) is optimal in terms of
            // readability and maintainability.
            Dispose(false);
        }
    }
}
