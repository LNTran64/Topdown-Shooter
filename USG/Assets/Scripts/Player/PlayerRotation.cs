using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRotation : Rotator
{
    // Detect Mouse Location on Screen
    private void OnLook(InputValue value)
    {
        //UIScreen pause check added by Linh Tran
        if (UIScreen.Paused == false)
        {
           Vector2 mousePosition = Camera.main.ScreenToWorldPoint(value.Get<Vector2>());
            LookAt(mousePosition); 
        }
    }
}
//Rest of the script provided by Pandemonium (https://www.youtube.com/watch?v=bwyHIojS99o)