using UnityEngine;
using UnityEngine.InputSystem;

public class AnimateHandOninput : MonoBehaviour
{
    public InputActionProperty triggerValue;
    public InputActionProperty gripValue;

    public Animator handAnimator;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float trigger = triggerValue.action.ReadValue<float>();
        handAnimator.SetFloat("Trigger", trigger);

        float grip = gripValue.action.ReadValue<float>();
        handAnimator.SetFloat("Grip", grip);
    }
}
