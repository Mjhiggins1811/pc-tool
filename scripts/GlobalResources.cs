using Godot;
using PC.Utils;
using System;

public partial class GlobalResources : Node
{
    public static GlobalResources Instance { get; private set; }

    public DataAccessor DataConnection { get; private set; }

    public bool Connected = false;

    public GlobalResources()
    {
        Instance = this;
    }

    public void StartDataConnection(string dBFile)
    {
		DataConnection = new DataAccessor($"Data Source={dBFile}");
        Connected = true;
    }
    
}
