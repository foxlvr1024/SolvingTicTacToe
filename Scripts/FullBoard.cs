using Godot;
using System;

public partial class FullBoard : Control
{
	private Board board;
	public override void _Ready()
	{
		board = GetNode<Board>("Board");
		UnShow();
	}
	public void Show(int state)
	{
		board.Show(state);
		Visible = true;
	}
	public void UnShow()
	{
		Visible = false;
	}
}
