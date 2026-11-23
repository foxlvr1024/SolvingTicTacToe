using Godot;
using System;

public partial class OSureWin : Check
{
    public bool Pass(State state)
    {
        int xs = state.GetState() % 512;
        int os = (state.GetState()-xs) / 512;
        if(TicTacToe.HasWon(xs)) return false;
        if(TicTacToe.HasWon(os)) return true;
        if(TicTacToe.GetMoves(state.GetState())==9) return false;
        if(TicTacToe.GetMoves(state.GetState())%2==1)
        {
            if(TicTacToe.GetColoredNodes(state.GetState())>0) return true;
        }
        else
        {
            if(TicTacToe.GetColoredNodes(state.GetState())==TicTacToe.GetNextNodes(state.GetState()) && TicTacToe.GetNextNodes(state.GetState())>0) return true;
        }

        return false;
    }
}
