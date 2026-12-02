using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-200)]
public class RoleDebug : MonoBehaviour
{
    [Header("0 = Chef, 1 = Server. Select P1")]
    public int roleToTest = 1;

    void Awake()
    {
#if UNITY_EDITOR
        if (GameSession.CharacterIndex[0] != -1) return;

        GameSession.CharacterIndex[0] = roleToTest;
        GameSession.CharacterIndex[1] = 1 - roleToTest;

        GameSession.Pads[0] = null;
        GameSession.Pads[1] = null;

        if (Gamepad.all.Count > 0) GameSession.Pads[0] = Gamepad.all[0];
        if (Gamepad.all.Count > 1) GameSession.Pads[1] = Gamepad.all[1];
#endif
    }
}
