using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class Game : MonoBehaviour
{
    public Button[,] playerButtons;
    public Button[,] enemyButtons;

    public int[,] playerBoard;
    public int[,] enemyBoard;

    public int currentShipSize = 3;
    public int currentDirection = 0;
    public bool placementPhase = true;
    private Queue<int> shipsToPlace = new Queue<int>(new[] { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 });


    private Queue<(int, int)> targetQueue = new Queue<(int, int)>();

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            currentDirection = (currentDirection == 0 ? 1 : 0);
    }

    public void Init(int rows, int cols)
    {
        playerButtons = new Button[rows, cols];
        enemyButtons = new Button[rows, cols];

        playerBoard = new int[rows, cols];
        enemyBoard = new int[rows, cols];

        PlaceShips(enemyBoard);

        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                playerBoard[i, j] = 0;
    }

    public void ShowPlayerShips()
    {
        for (int i = 0; i < playerButtons.GetLength(0); i++)
        {
            for (int j = 0; j < playerButtons.GetLength(1); j++)
            {
                if (playerBoard[i, j] == 1 && playerButtons[i, j] != null)
                {
                    playerButtons[i, j].GetComponent<Image>().color = Color.blue;
                }
            }
        }
    }

    public void MakeMove(int row, int col)
    {
        if (!enemyButtons[row, col].interactable) return;

        if (enemyBoard[row, col] == 1)
        {
            enemyButtons[row, col].GetComponent<Image>().color = Color.black;
            enemyBoard[row, col] = 2;

            if (IsShipSunk(enemyBoard, row, col))
                MarkSurroundings(enemyBoard, enemyButtons, row, col, Color.antiqueWhite);
        }
        else
        {
            enemyButtons[row, col].GetComponent<Image>().color = Color.antiqueWhite;
            enemyBoard[row, col] = 3;
        }

        enemyButtons[row, col].interactable = false;

        if (AllShipsDestroyed(enemyBoard))
        {
            Debug.Log("Игрок победил!");
            EndGame();
            return;
        }

        BotMove();
    }

    private void BotMove()
    {
        if (targetQueue.Count > 0)
        {
            var (r, c) = targetQueue.Dequeue();
            if (IsValidCell(r, c) && (playerBoard[r, c] == 0 || playerBoard[r, c] == 1))
            {
                MakeBotShot(r, c);
                return;
            }
        }

        RandomMove();
    }

    private void MakeBotShot(int row, int col)
    {
        if (playerBoard[row, col] == 1)
        {
            playerButtons[row, col].GetComponent<Image>().color = Color.black;
            playerBoard[row, col] = 2;

            int[,] dirs = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };
            for (int d = 0; d < 4; d++)
            {
                int r = row + dirs[d, 0], c = col + dirs[d, 1];
                if (IsValidCell(r, c) && playerBoard[r, c] == 0)
                    targetQueue.Enqueue((r, c));
            }

            if (IsShipSunk(playerBoard, row, col))
                MarkSurroundings(playerBoard, playerButtons, row, col, Color.gray);
        }
        else
        {
            playerButtons[row, col].GetComponent<Image>().color = Color.gray;
            playerBoard[row, col] = 3;
        }

        playerButtons[row, col].interactable = false;

        if (AllShipsDestroyed(playerBoard))
        {
            Debug.Log("Бот победил!");
            EndGame();
        }
    }

    private bool IsShipSunk(int[,] board, int row, int col)
    {
        List<(int, int)> shipCells = new List<(int, int)>();
        shipCells.Add((row, col));

        int[,] dirs = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };
        for (int d = 0; d < 4; d++)
        {
            int r = row + dirs[d, 0], c = col + dirs[d, 1];
            while (IsValidCell(r, c) && (board[r, c] == 1 || board[r, c] == 2))
            {
                shipCells.Add((r, c));
                r += dirs[d, 0]; c += dirs[d, 1];
            }
        }

        foreach (var (r, c) in shipCells)
        {
            if (board[r, c] == 1) return false;
        }

        return true;
    }

    private void MarkSurroundings(int[,] board, Button[,] buttons, int row, int col, Color missColor)
    {
        int[,] dirs = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };
        Queue<(int, int)> queue = new Queue<(int, int)>();
        queue.Enqueue((row, col));

        HashSet<(int, int)> visited = new HashSet<(int, int)>();

        while (queue.Count > 0)
        {
            var (r, c) = queue.Dequeue();
            if (visited.Contains((r, c))) continue;
            visited.Add((r, c));

            if (board[r, c] == 2)
            {
                for (int dr = -1; dr <= 1; dr++)
                {
                    for (int dc = -1; dc <= 1; dc++)
                    {
                        int nr = r + dr, nc = c + dc;
                        if (IsValidCell(nr, nc) && board[nr, nc] == 0)
                        {
                            board[nr, nc] = 3;
                            buttons[nr, nc].GetComponent<Image>().color = missColor;
                            buttons[nr, nc].interactable = false;
                        }
                    }
                }

                for (int d = 0; d < 4; d++)
                {
                    int nr = r + dirs[d, 0], nc = c + dirs[d, 1];
                    if (IsValidCell(nr, nc) && board[nr, nc] == 2)
                        queue.Enqueue((nr, nc));
                }
            }
        }
    }

    private void RandomMove()
    {
        var freeCells = new List<(int, int)>();
        for (int i = 0; i < playerBoard.GetLength(0); i++)
        {
            for (int j = 0; j < playerBoard.GetLength(1); j++)
            {
                if (playerBoard[i, j] == 0 || playerBoard[i, j] == 1)
                    freeCells.Add((i, j));
            }
        }

        if (freeCells.Count == 0) return;

        var choice = freeCells[Random.Range(0, freeCells.Count)];
        MakeBotShot(choice.Item1, choice.Item2);
    }

    private bool IsValidCell(int r, int c)
    {
        return r >= 0 && r < playerBoard.GetLength(0) &&
               c >= 0 && c < playerBoard.GetLength(1);
    }

    private bool AllShipsDestroyed(int[,] board)
    {
        foreach (int cell in board)
        {
            if (cell == 1) return false;
        }
        return true;
    }

    private void EndGame()
    {
        foreach (var btn in enemyButtons)
        {
            btn.interactable = false;
        }
        foreach (var btn in playerButtons)
        {
            btn.interactable = false;
        }
    }

    void PlaceShips(int[,] board)
    {
        PlaceShip(board, 4);
        for (int i = 0; i < 2; i++) PlaceShip(board, 3);
        for (int i = 0; i < 3; i++) PlaceShip(board, 2);
        for (int i = 0; i < 4; i++) PlaceShip(board, 1);
    }

    void PlaceShip(int[,] board, int size)
    {
        bool placed = false;
        int rows = board.GetLength(0);
        int cols = board.GetLength(1);

        while (!placed)
        {
            int direction = Random.Range(0, 2);
            int row = Random.Range(0, rows);
            int col = Random.Range(0, cols);

            if (CanPlaceShip(board, row, col, size, direction))
            {
                for (int i = 0; i < size; i++)
                {
                    if (direction == 0) board[row, col + i] = 1;
                    else board[row + i, col] = 1;
                }
                placed = true;
            }
        }
    }

    bool CanPlaceShip(int[,] board, int row, int col, int size, int direction)
    {
        if (board == null)
        {
            Debug.Log("CanPlaceShip: board == null");
            return false;
        }

        int rows = board.GetLength(0);
        int cols = board.GetLength(1);

        if (row < 0 || col < 0 || row >= rows || col >= cols)
        {
            Debug.Log($"CanPlaceShip: start out of bounds ({row},{col})");
            return false;
        }

        if (direction == 0 && col + size > cols)
        {
            Debug.Log($"CanPlaceShip: horizontal out of bounds ({col}+{size} > {cols})");
            return false;
        }
        if (direction == 1 && row + size > rows)
        {
            Debug.Log($"CanPlaceShip: vertical out of bounds ({row}+{size} > {rows})");
            return false;
        }

        for (int i = 0; i < size; i++)
        {
            int r = row + (direction == 1 ? i : 0);
            int c = col + (direction == 0 ? i : 0);

            if (board[r, c] != 0)
            {
                Debug.Log($"CanPlaceShip: cell occupied at ({r},{c}) value={board[r,c]}");
                return false;
            }

            for (int dr = -1; dr <= 1; dr++)
            {
                for (int dc = -1; dc <= 1; dc++)
                {
                    int nr = r + dr, nc = c + dc;
                    if (nr >= 0 && nr < rows && nc >= 0 && nc < cols)
                    {
                        if (board[nr, nc] != 0)
                        {
                            Debug.Log($"CanPlaceShip: surrounding occupied at ({nr},{nc}) value={board[nr,nc]}");
                            return false;
                        }
                    }
                }
            }
        }
        return true;
    }

    public void OnPlayerCellClick(int row, int col)
    {
        if (!placementPhase) return;

        if (playerBoard == null)
        {
            Debug.Log("OnPlayerCellClick: playerBoard == null. Вы должны вызвать Init(rows, cols) перед размещением кораблей.");
            return;
        }

        if (shipsToPlace.Count == 0)
        {
            placementPhase = false;
            Debug.Log("Розстановка завершена, починаємо гру!");
            return;
        }

        int size = shipsToPlace.Peek();

        if (!CanPlaceShip(playerBoard, row, col, size, currentDirection))
        {
            Debug.Log($"Невозможно разместить корабль: size={size}, dir={(currentDirection==0? "H" : "V")}, start=({row},{col}), board={playerBoard.GetLength(0)}x{playerBoard.GetLength(1)}");
            return;
        }

        bool success = PlaceShipManual(playerBoard, row, col, size, currentDirection);

        if (success)
        {
            shipsToPlace.Dequeue();
            ShowPlayerShips();
            Debug.Log($"Корабель {size}-палубний розміщено на ({row},{col})");
        }
        else
        {
            Debug.Log("Не можна розмістити корабель тут!");
        }
    }

    public bool PlaceShipManual(int[,] board, int row, int col, int size, int direction)
    {
        if (!CanPlaceShip(board, row, col, size, direction)) return false;

        for (int i = 0; i < size; i++)
        {
            int r = row + (direction == 1 ? i : 0);
            int c = col + (direction == 0 ? i : 0);
            board[r, c] = 1;
        }
        return true;
    }
}