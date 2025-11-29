using System;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class State : MonoBehaviour
{
    public enum StateType {Paused, Played};
    public StateType CurrentState = StateType.Played;

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            switchState();
        }
    }
    public void switchState() {
        Debug.Log("here");
        switch (CurrentState) {
            case StateType.Paused:
                CurrentState = StateType.Played;
                break;
            case StateType.Played:
                CurrentState = StateType.Paused;
                break;
        }
        setTime();
    }
    public StateType getState() {
        return CurrentState;
    }

    public void setTime() {
        switch (CurrentState) { 
            case StateType.Paused:
                PauseState.setTime();
                break;
            case StateType.Played:
                PlayState.setTime();
                break;
        }
    }
}
