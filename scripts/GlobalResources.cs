using Godot;
using Microsoft.Data.Sqlite;
using PC.Utils;
using System;

public partial class GlobalResources : Node
{
    public static GlobalResources Instance { get; private set; }

    public DataAccessor DataConnection { get; private set; }

    public bool Connected = false;

    [Signal]
    public delegate void ConnectionEstablishedEventHandler();

    public GlobalResources()
    {
        Instance = this;
    }

    public void StartDataConnection(string dBFile)
    {
        try
		{
			DataConnection = new DataAccessor($"Data Source={dBFile}");
		}
		catch(SqliteException e)
		{
			// error in the connection
			GD.Print($"Error opening db:\n{e}");
            Connected = false;
            return;
		}
		
		
        Connected = true;
        EmitSignal(SignalName.ConnectionEstablished);
    }
}
