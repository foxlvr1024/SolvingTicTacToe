using Godot;
using System;

public partial class CheckManager : Node
{
    private static CheckManager instance;

    public static CheckManager GetInstance()
    {
        if(instance == null) instance = new CheckManager();
        return instance;
    }

    private AnyWinCheck anyWinCheck;
    private Reset reset;
    private XSureWin xSureWin;
    private CheckManager()
    {
        anyWinCheck = new AnyWinCheck();
        reset = new Reset();
        xSureWin = new XSureWin();
    }


    public AnyWinCheck GetAnyWinCheck()
    {
        return anyWinCheck;
    }
    public Reset Reset()
    {
        return reset;
    }
    public XSureWin GetXSureWin()
    {
        return xSureWin;
    }
}
