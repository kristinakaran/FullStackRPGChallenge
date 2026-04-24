using System;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    private GameState _currentState;

    public event Action<GameState> OnGameStateChanged;

    public GameState CurrentState => _currentState;


    public GameManager()
    {
        ChangeState(GameState.RunOverview);
    }
    
    public void ChangeState(GameState newState) => ChangeState(newState, false);

    private void ChangeState(GameState newState, bool force = false)
    {
        if (!force && _currentState == newState)
        {
            return;
        }

        _currentState = newState;
        OnGameStateChanged?.Invoke(_currentState);

        Debug.Log($"Game state changed to: {_currentState}");
    }
}