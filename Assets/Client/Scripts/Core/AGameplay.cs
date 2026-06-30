using System;

namespace Client.Core
{
    public abstract class AGameplay
    {
        public enum EndVariant { Successful, Failed, Quit, Disconnect,ApplicationPause,Empty,PreSuccessfulEnd}

        public event Action OnPrepared;
        public event Action OnStart;
        public event Action<bool> OnEndStep;
        public event Action<EndVariant> OnEnd;
        
       
        

        public virtual void Prepare()
        {
            OnPrepared?.Invoke();
        }

        public virtual void Start()
        {
            OnStart?.Invoke();
        }

        public virtual void EndStep(bool success)
        {
            OnEndStep?.Invoke(success);
        }

        public virtual void End(EndVariant endVariant)
        {
            OnEnd?.Invoke(endVariant);    
        }

        public virtual void Dispose()
        {
            OnEndStep = null;
        }
    }
}