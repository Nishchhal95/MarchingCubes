using System;
using UnityEngine;

public class CornerNodeController : MonoBehaviour
{
    public event Action OnCornerNodeClicked;
    
    private void OnMouseDown()
    {
        Debug.Log("ON CLICKED");
        OnCornerNodeClicked?.Invoke();
    }
}
