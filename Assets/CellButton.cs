using UnityEngine;

public class CellButton : MonoBehaviour
{
    public Game gameManager;
    public int row;
    public int column;
    public bool isPlayerGrid;

    public void OnClick()
    {
        Debug.Log($"Click: row={row}, col={column}, isPlayerGrid={isPlayerGrid}");
        if (gameManager == null) return;

        if (isPlayerGrid)
            gameManager.OnPlayerCellClick(row, column);
        else
            gameManager.MakeMove(row, column);
    }
}