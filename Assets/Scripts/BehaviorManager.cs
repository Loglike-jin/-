using System.Collections.Generic;
using UnityEngine;

public class BehaviorController : MonoBehaviour
{
    private Queue<IState> _stateQueue;
    private Coroutine _currentBehaveCoroutine;
    private IState _currentState;
    private Dictionary<string, IState> statesDict = new Dictionary<string, IState>();


    private void Update()
    {
    }   

    public void UploadState(string code, IState state)
    {
        if (!statesDict.ContainsKey(code))
        {
            statesDict.Add(code, state);
        }
        else
        {
            statesDict[code] = state; 
        }
    }

    public void ChangeState(string code)
    {
        if (statesDict.TryGetValue(code, out IState nextState))
        {
            _currentState?.OnStateExit();
            _currentState = nextState;
        }
        else
        {
            Debug.LogError($"State with code {code} does not exist in the FSM.");
        }
    }



    private void EnqueueState(IState state)
    {
        _stateQueue.Enqueue(state);
    }
    private void DequeueState()
    {
        if (_stateQueue.Count > 0)
        {
            _stateQueue.Dequeue();
        }
    }
    public void ClearStatesQueue()
    {
        _stateQueue.Clear();
    }



    public void StartBehaveCoroutine(IEnumerator<YieldInstruction> coroutine)
    {
        if (_currentBehaveCoroutine != null)
        {
            StopCoroutine(_currentBehaveCoroutine);
        }
        _currentBehaveCoroutine = StartCoroutine(coroutine);
    }
    public void StopBehaveCoroutine()
    {
        if (_currentBehaveCoroutine != null)
        {
            StopCoroutine(_currentBehaveCoroutine);
            _currentBehaveCoroutine = null;
        }
    }
}
