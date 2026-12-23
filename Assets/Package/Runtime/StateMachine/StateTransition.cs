using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Pacore.PashaBibko.StateMachine
{
    public interface IStateTransition<TData> where TData : struct
    {
        internal bool Construct(Dictionary<Type, StateNode<TData>> nodes);

        internal BaseState<TData> GetNewState();
        public IPredicate Condition { get; }
    }

    public class StateTransition<DataTy, ToTy> : IStateTransition<DataTy>
        where ToTy : BaseState<DataTy>
        where DataTy : struct
    {
        public IPredicate Condition { get; }
        
        public BaseState<DataTy> mToState;

        public StateTransition(IPredicate condition)
        {
            Condition = condition;
        }

        bool IStateTransition<DataTy>.Construct(Dictionary<Type, StateNode<DataTy>> nodes)
        {
            // Makes sure that there is a node for the type it is transitioning to
            if (!nodes.TryGetValue(typeof(ToTy), out StateNode<DataTy> node))
            {
                Debug.LogError($"Could not find state node for {typeof(ToTy).Name}");
                return false;
            }

            // Stores the state so we do not have to do a lookup everytime
            mToState = node.State;
            return true;
        }
        
        BaseState<DataTy> IStateTransition<DataTy>.GetNewState() => mToState;
    }

    public class RandomStateTransition<DataTy> : IStateTransition<DataTy> where DataTy : struct
    {
        private readonly List<BaseState<DataTy>> mPossibleStates = new();
        private readonly Type[] mPossibleTypes;
        
        public IPredicate Condition { get; }

        public RandomStateTransition(IPredicate condition, Type[] possibleTypes)
        {
            mPossibleTypes = possibleTypes;
            Condition = condition;
        }

        bool IStateTransition<DataTy>.Construct(Dictionary<Type, StateNode<DataTy>> nodes)
        {
            // Loops over ALL the types to make sure they are all valid 
            bool success = true;
            foreach (Type type in mPossibleTypes)
            {
                if (!nodes.TryGetValue(type, out StateNode<DataTy> node))
                {
                    Debug.LogError($"Could not find state node for {type.Name}");
                    success = false;
                    continue; // Doesn't return early so all errors are logged
                }
                
                mPossibleStates.Add(node.State);
            }

            return success;
        }

        BaseState<DataTy> IStateTransition<DataTy>.GetNewState()
        {
            int index = Random.Range(0, mPossibleStates.Count);
            return mPossibleStates[index];
        }
    }
}
