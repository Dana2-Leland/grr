using UnityEngine;

public class PauseState : State
{
    new static public void setTime()
    {
        Time.timeScale = 0.0f;
    }

}
