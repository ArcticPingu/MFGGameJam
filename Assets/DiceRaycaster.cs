using UnityEngine;
using UnityEngine.InputSystem;

public class DiceRaycaster : MonoBehaviour
{
    public LayerMask diceMask;
    public Dice draggingDice;

    void Update()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        
        var hit = Physics2D.Raycast(mousePos, new Vector3(0,0,1), 10, diceMask);

        if(hit && Mouse.current.leftButton.IsPressed())
        {
            draggingDice = hit.collider.gameObject.GetComponent<Dice>();
        }

        if(!Mouse.current.leftButton.IsPressed())
            draggingDice = null;

        if(draggingDice != null)
            draggingDice.OnDrag();
    }
}
