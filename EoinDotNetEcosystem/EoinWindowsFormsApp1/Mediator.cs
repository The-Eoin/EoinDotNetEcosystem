using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EoinWindowsFormsApp1
{
    //This is one of many ways to create a Singleton - class which only
    //ever has one instance.
    public sealed class Mediator
    {
        //When the class gets created it instanciates an 'instance' of itself
        //referenced by '_Instance', a class (static) readonly (can only be set when declared, as 
        //here, or in a constructor (which I think for a static member would need to be in 
        // a class, i.e. static, constructor) member. 

        //static members
        private static readonly Mediator _Instance = new Mediator();
        //hide the constructor:-
        private Mediator() { }

        public static Mediator GetInstance()
        {
            return _Instance;
        }

        //Instance functionality
        public event EventHandler<JobChangedEventArgs> JobChanged;

        public void OnJobChanged(object sender, Job job)
        { 
            var jobChangeDelegate = JobChanged as EventHandler<JobChangedEventArgs>;
            if (jobChangeDelegate != null)
            {
                jobChangeDelegate(sender, new JobChangedEventArgs { Job = job });
            }
        }

    }
}
