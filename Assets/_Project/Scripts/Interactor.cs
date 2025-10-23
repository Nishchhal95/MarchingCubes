using System;
using UnityEngine;

public class Interactor : MonoBehaviour
{
    public static event Action<Vector3> OnMouseLeftClicked;
    public static event Action<Vector3> OnMouseRightClicked;

    [SerializeField] private bool holdClick = false;
    [SerializeField] private Camera mainCamera;
    
    private void Update()
    {
        HandleMouseClick();
    }

    private void HandleMouseClick()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -mainCamera.transform.position.z; 
        Vector3 worldMousePos = mainCamera.ScreenToWorldPoint(mousePos);

        if (holdClick)
        {
            if (Input.GetMouseButton(0))
            {
                OnMouseLeftClicked?.Invoke(worldMousePos);
            }
            
            if (Input.GetMouseButton(1))
            {
                OnMouseRightClicked?.Invoke(worldMousePos);
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                OnMouseLeftClicked?.Invoke(worldMousePos);
            }
            
            if (Input.GetMouseButtonDown(1))
            {
                OnMouseRightClicked?.Invoke(worldMousePos);
            }
        }
    }
}
