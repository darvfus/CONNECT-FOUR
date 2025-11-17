using System;
using System.Collections.Generic;

namespace ConnectFour
{
    public class GameState
    {
        public enum WinState
        {
            None,
            Player1_Wins,
            Player2_Wins,
            Tie
        }

        public int PlayerTurn { get; private set; } = 1;
        public int CurrentTurn { get; private set; } = 0;

        public int[,] Board { get; private set; } = new int[6, 7];

        // PROPIEDADES NECESARIAS
        public int Player1Streak { get; private set; } = 0;
        public int Player2Streak { get; private set; } = 0;

        public List<string> MoveHistory { get; private set; } = new();

        public void ResetBoard()
        {
            Board = new int[6, 7];
            PlayerTurn = 1;
            CurrentTurn = 0;
        }

        public void ResetHistory()
        {
            MoveHistory.Clear();
        }

        public int PlayPiece(byte col)
        {
            if (col > 6)
                throw new ArgumentException("Column outside board");

            for (int row = 5; row >= 0; row--)
            {
                if (Board[row, col] == 0)
                {
                    Board[row, col] = PlayerTurn;

                    MoveHistory.Add($"Player {PlayerTurn} → Column {col}");
                    CurrentTurn++;

                    var landingRow = row;

                    PlayerTurn = (PlayerTurn == 1) ? 2 : 1;

                    return landingRow;
                }
            }

            throw new ArgumentException("Column is full");
        }

        public WinState CheckForWin()
        {
            // Horizontal
            for (int r = 0; r < 6; r++)
                for (int c = 0; c < 4; c++)
                    if (IsFour(Board[r, c], Board[r, c + 1], Board[r, c + 2], Board[r, c + 3]))
                        return Winner(Board[r, c]);

            // Vertical
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 7; c++)
                    if (IsFour(Board[r, c], Board[r + 1, c], Board[r + 2, c], Board[r + 3, c]))
                        return Winner(Board[r, c]);

            // Diagonal down
            for (int r = 0; r < 3; r++)
                for (int c = 0; c < 4; c++)
                    if (IsFour(Board[r, c], Board[r + 1, c + 1], Board[r + 2, c + 2], Board[r + 3, c + 3]))
                        return Winner(Board[r, c]);

            // Diagonal up
            for (int r = 3; r < 6; r++)
                for (int c = 0; c < 4; c++)
                    if (IsFour(Board[r, c], Board[r - 1, c + 1], Board[r - 2, c + 2], Board[r - 3, c + 3]))
                        return Winner(Board[r, c]);

            // Tie
            if (CurrentTurn >= 42)
                return WinState.Tie;

            return WinState.None;
        }

        private bool IsFour(int a, int b, int c, int d)
        {
            return a != 0 && a == b && b == c && c == d;
        }

        private WinState Winner(int v)
        {
            return v == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;
        }

        public void RegisterWin(int player)
        {
            if (player == 1)
            {
                Player1Streak++;
                Player2Streak = 0;
            }
            else
            {
                Player2Streak++;
                Player1Streak = 0;
            }
        }
    }
}
