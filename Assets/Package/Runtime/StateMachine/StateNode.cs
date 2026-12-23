using System.Collections.Generic;

namespace Pacore.PashaBibko.StateMachine
{
    internal class StateNode<TData> where TData : struct
    {
        public HashSet<IStateTransition<TData>> Transitions { get; }
        public BaseState<TData> State { get; }

        public StateNode(BaseState<TData> state)
        {
            Transitions = new HashSet<IStateTransition<TData>>();
            State = state;
        }
    }
}
