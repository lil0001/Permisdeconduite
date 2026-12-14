using UnityEngine;
using UnityEngine.InputSystem;

public class CarInput : MonoBehaviour
{
    public CarController car;
    public CarLights lights;
    public CarHorn horn;

    void Update()
    {
        float throttle = 0f;
        float steer = 0f;
        bool handbrake = false;
        bool hornPressed = false;

        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed)    throttle += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed)  throttle -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) steer += 1f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed)  steer -= 1f;
            if (kb.spaceKey.isPressed) handbrake = true;

            if (kb.qKey.wasPressedThisFrame) lights.ToggleLeft();
            if (kb.eKey.wasPressedThisFrame) lights.ToggleRight();
            if (kb.xKey.wasPressedThisFrame) lights.ToggleHazard();
            if (kb.lKey.wasPressedThisFrame) lights.ToggleHeadlights();
            if (kb.hKey.isPressed) hornPressed = true;
        }

        Gamepad gp = Gamepad.current;
        if (gp != null)
        {
            throttle += gp.rightTrigger.ReadValue() - gp.leftTrigger.ReadValue();
            steer += gp.leftStick.x.ReadValue();
            if (gp.buttonSouth.isPressed) handbrake = true;

            if (gp.dpad.left.wasPressedThisFrame)  lights.ToggleLeft();
            if (gp.dpad.right.wasPressedThisFrame) lights.ToggleRight();
            if (gp.dpad.up.wasPressedThisFrame)    lights.ToggleHeadlights();
            if (gp.buttonNorth.isPressed) hornPressed = true;
        }

        car.SetInput(throttle, steer, handbrake);
        if (horn != null) horn.SetHorn(hornPressed);
    }
}