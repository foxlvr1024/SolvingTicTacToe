using Godot;
using System;

public partial class Board : GridContainer
{
	private Label[] labels;

    public override void _Ready()
    {
        labels = new Label[9];
		for(int i=0;i<9;i++)
		{
			labels[i] = GetNode<Label>("Label" + (i+1).ToString());
		}
		Show(128);
// 		##X
// 		XX#
// 		O#O

    }

	public void Show(int state)
	{
		Reset();
		if(!TicTacToe.IsValid(state)) return;
		for(int i=0;i<9;i++)
		{
			if(TicTacToe.IsBinTrue(state,i)) labels[i].Text = "X";
			else if(TicTacToe.IsBinTrue(state,i+9)) labels[i].Text = "O";
		}
	}
	public void Reset()
	{
		for(int i=0;i<9;i++)
		{
			labels[i].Text = "";
		}
	}
}
