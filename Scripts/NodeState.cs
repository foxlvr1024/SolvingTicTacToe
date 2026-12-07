using Godot;
using System;

public partial class NodeState : ColorRect
{
	private int state;
	private Color clr;
	
    public override void _Ready()
    {
		clr = new Color("ffffff");
        //state=0;
    }
	public void SetState(int state)
	{
		this.state=state;
	}
	public int GetState()
	{
		return state;
	}
	public void AddEdge(Vector2 pos1, Vector2 pos2)
	{
		Line2D line = new Line2D();
		line.AddPoint(pos1);
		line.AddPoint(pos2);
		line.DefaultColor = new Color("000000");
		line.Width = 1.5f;
		line.ShowBehindParent=true;
		line.ZAsRelative=false;

		AddChild(line);
	}
	public void _on_gui_input(InputEvent e)
	{
		if(e is InputEventMouseButton mb)
		{
			if(mb.ButtonIndex == MouseButton.Right && mb.Pressed)
			{
				if(mb.ShiftPressed)
				{
					View(state);
					Main.Show(state);
				}
				else
				{
					if(Color==clr)
					{
						Color = new Color("ff0000");
						SetLines(7);
					}
					else
					{
						Color = clr;
						SetLines(-1);
					}
				}
			}
		}
	}
	public void SetLines(int z)
	{
		foreach(Line2D line in GetChildren())
		{
			line.ZIndex=z;
			line.DefaultColor = z>0 ? new Color("ffea00") : new Color("000000");
		}
	}

	public void View(int n)
	{
		GD.Print("======");
		GD.Print(n);
		int xs = n%512;
		int os = (n-xs)/512;
		string s ="";
		for(int i=0;i<9;i++)
		{
			if(TicTacToe.IsBinTrue(xs,i)) s+='X';
			else if(TicTacToe.IsBinTrue(os,i)) s+='O';
			else s+='#';

			if(i==2 || i==5 || i==8)
			{
				GD.Print(s);
				s="";
			}
		}

	}
	public Color GetDefaultColor()
	{
		return clr;
	}
	public void SetDefaultColor(Color clr)
	{
		if(this.clr == Color) Color = clr;
		this.clr=clr;

	}

}
