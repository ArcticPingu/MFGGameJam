using UnityEngine;
using UnityEngine.InputSystem;

public class DiceRaycaster : MonoBehaviour
{
    public LayerMask diceMask;
    public Dice draggingDice;
    public Dice hoveringDice;


    void Update()
    {
        if(GameManager.Instance.state != GameManager.GameState.planing && GameManager.Instance.state != GameManager.GameState.upgrade)
            return;

        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
        
        var hit = Physics2D.Raycast(mousePos, new Vector3(0,0,1), 10, diceMask);

        if(hit)
            hoveringDice = hit.collider.gameObject.GetComponent<Dice>();
        else
            hoveringDice = null;
        

        if(hit && Mouse.current.leftButton.IsPressed() && draggingDice == null)
        {
            draggingDice = hoveringDice;
        }

        if(!Mouse.current.leftButton.IsPressed())
            draggingDice = null;

        if(draggingDice != null)
        {
            draggingDice.OnDrag();
            GameManager.Instance.ui.ShowInfo(draggingDice);
        }

        if(hoveringDice != null)
        {
            GameManager.Instance.ui.ShowInfo(hoveringDice);
            hoveringDice.OnHover(GameManager.Instance.state == GameManager.GameState.upgrade);
        }
            
    }
}
