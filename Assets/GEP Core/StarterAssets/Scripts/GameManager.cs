using UnityEngine;
/*
  Can still add:
    class-based state machine with additional states
 */
public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public bool hasChangedState = false;
    public enum GameState { GAMEPLAY, PAUSE};
    public GameState state;
    void Start()
    {
        state = GameState.GAMEPLAY;
    }

    // Update is called once per frame
    void Update()
    {
        switch (state) { 
            case(GameState.GAMEPLAY):
                if (Input.GetKeyDown(KeyCode.Escape)) {
                    hasChangedState = true;
                    state = GameState.PAUSE;
                    LateUpdate();
                }
                break;
            case(GameState.PAUSE):
                if (Input.GetKeyDown(KeyCode.Escape)) {
                    hasChangedState = true;
                    state = GameState.GAMEPLAY;
                    LateUpdate();
                }
                break;

        }
    }
    private void LateUpdate()
    {
        if (hasChangedState) {
            hasChangedState = false;
            switch (state) { 
                case( GameState.GAMEPLAY):
                    Time.timeScale = 1.0f;
                    break;
                case( GameState.PAUSE):
                    Time.timeScale = 0.0f;
                    break;
            }
        }
    }
    public bool isPaused()
    {
        if(state == GameState.PAUSE) return true;
        return false;
    }
}

