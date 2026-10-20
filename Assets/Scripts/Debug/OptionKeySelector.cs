using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using Yarn.Unity;

public class OptionKeySelector : MonoBehaviour
{
    [SerializeField] private OptionsPresenter optionsPresenter; // Drag your Options Presenter here

    void Update()
    {
        // Detect E key press
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            // Check if options are currently displayed
            if (optionsPresenter != null && optionsPresenter.isActiveAndEnabled)
            {
                // Get the currently selected UI object (usually the option highlighted in blue)
                GameObject currentSelected = EventSystem.current.currentSelectedGameObject;
                
                if (currentSelected != null)
                {
                    // Simulate clicking this UI object
                    ExecuteEvents.Execute(currentSelected, new PointerEventData(EventSystem.current), ExecuteEvents.submitHandler);
                }
            }
        }
    }
}