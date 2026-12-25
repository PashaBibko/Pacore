using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Pacore.StateMachine
{
    public class StateMachineBehaviour<TData> : MonoBehaviour where TData : struct
    {
        private readonly HashSet<IStateTransition<TData>> mGlobalTransitions = new();
        private readonly Dictionary<Type, StateNode<TData>> mNodes = new();
        
        [field: SerializeField] public TData SharedData;

        private StateNode<TData> mCurrentNode;
        private bool mSetInitialState;
        
        protected void Start()
        {
            // Makes sure the initial state has been set
            if (mCurrentNode == null)
            {
                Debug.LogError($"State type {GetType().Name} has not had its initial state set");
                return;
            }

            // Lets the initial state's predicates initialize themselves (e.g. timers)
            NotifyPredicatesOfEntry(mCurrentNode);
        }

        // Tells the predicates of a node's transitions, and the global ones (which are active in every
        // state), that a state has been entered so they can reset (e.g. triggers and timers)
        private void NotifyPredicatesOfEntry(StateNode<TData> node)
        {
            foreach (IStateTransition<TData> transition in mGlobalTransitions)
                transition.Condition.OnStateEntered();

            foreach (IStateTransition<TData> transition in node.Transitions)
                transition.Condition.OnStateEntered();
        }
        
        // Tries to find any state that it can transition to. Only stops evaluating predicates early
        // when the state will actually change, so every predicate is otherwise evaluated each frame
        private BaseState<TData> TryTransition()
        {
            foreach (IStateTransition<TData> transition in mGlobalTransitions)
                if (TryGetNewState(transition, out BaseState<TData> state))
                    return state;
            
            foreach (IStateTransition<TData> transition in mCurrentNode.Transitions)
                if (TryGetNewState(transition, out BaseState<TData> state))
                    return state;

            return null;
        }

        // A transition into the active state (e.g. a global one) is not a change, so keeps evaluating
        private bool TryGetNewState(IStateTransition<TData> transition, out BaseState<TData> state)
        {
            state = transition.Condition.Evaluate() ? transition.GetNewState() : null;
            return state != null && state != mCurrentNode.State;
        }
        
        protected void Update()
        {
            // Tries to change to any valid states
            BaseState<TData> newState = TryTransition();
            if (newState != null) ChangeState(newState);
            
            // Calls the update function of the active state
            mCurrentNode.State.OnUpdate(ref SharedData);
        }

        protected void FixedUpdate()
            => mCurrentNode.State.OnFixedUpdate(ref SharedData);

        protected void LateUpdate()
            => mCurrentNode.State.OnLateUpdate(ref SharedData);

        protected void ChangeState(BaseState<TData> state)
        {
            // Trying to turn into itself
            if (state == mCurrentNode.State)
            {
                Debug.LogWarning($"Trying to change state into active state [{state.mType.Name}]");
                return;
            }
            
            mCurrentNode.State.OnExitState(ref SharedData);
            mCurrentNode.State.StopAllCoroutines();
            
            mCurrentNode = mNodes[state.mType];

            // Predicates are reset before OnEnterState so triggers set inside it are not cleared
            NotifyPredicatesOfEntry(mCurrentNode);
            mCurrentNode.State.OnEnterState(ref SharedData);
        }

        protected void AddTransition(IStateTransition<TData> transition)
        {
            if (transition.Construct(mNodes))
                mGlobalTransitions.Add(transition);
        }

        protected void AddTransitionFrom<FromTy>(IStateTransition<TData> transition)
        {
            if (!mNodes.TryGetValue(typeof(FromTy), out StateNode<TData> node))
                Debug.LogError($"State type {typeof(FromTy).Name} has not been registered");
            
            else if (transition.Construct(mNodes))
                node.Transitions.Add(transition);
        }

        protected T RegisterState<T>()
            where T : BaseState<TData>, new()
        {
            // Checks that the type does not already exist
            Type stateType = typeof(T);
            if (mNodes.ContainsKey(stateType))
            {
                Debug.LogError($"State type {stateType.Name} has already been registered");
                return null;
            }
            
            // Creates the instance and adds it to the nodes
            T instance = new();
            mNodes.Add(stateType, new StateNode<TData>(instance));
            
            // Initializes the object and returns it so it can be easily accessed later on
            instance.transform = transform;
            instance.mType = stateType;
            
            instance.OnAttach(ref SharedData);
            instance.mOwner = this;
            
            return instance;
        }

        protected T RegisterInitialState<T>()
            where T : BaseState<TData>, new()
        {
            // Stops the initial state being registered more than once
            if (mSetInitialState)
            {
                Debug.LogError("Cannot register two initial states");
                return null;
            }
            mSetInitialState = true;
            
            // Registers it normally but also sets it as the current state
            T state = RegisterState<T>();
            mCurrentNode = mNodes[state.mType];
            return state;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsState<T>() where T : BaseState<TData>
            => mCurrentNode.State.mType == typeof(T);
    }
}