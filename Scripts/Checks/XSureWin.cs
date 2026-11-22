using Godot;
using System;

public partial class XSureWin : Check
{
    public bool Pass(State state)
    {
        int xs = state.GetState() % 512;
        int os = (state.GetState()-xs) / 512;
        if(TicTacToe.HasWon(xs)) return true;
        if(TicTacToe.HasWon(os)) return false;
        if(TicTacToe.GetMoves(state.GetState())==9) return false;
        if(TicTacToe.GetMoves(state.GetState())%2==0)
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
