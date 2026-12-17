using Godot;
using Microsoft.Data.Sqlite;
using PC.Utils;
using PC.Models;
using System;
using PC.Models.Interfaces;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Runtime.InteropServices;
using System.Reflection;
using System.Diagnostics.CodeAnalysis;
using System.ComponentModel;

public partial class GlobalResources : Node
{
    public GlobalResources()
    {
        Instance = this;
    }

    public static GlobalResources Instance { get; private set; }

    public DataBaseConnection DataConnection { get; private set; }

    public IFolder SelectedFolder { get; set; }

    public Dictionary<int, string> MetaDataTypes { get; private set; }
    
    public bool Connected = false;

    [Signal]
    public delegate void ConnectionEstablishedEventHandler();
    
    [Signal]
    public delegate void PostConnectionGlobalDataReadyEventHandler();

    public void StartDataConnection(string dBFile)
    {
        try
		{
			DataConnection = new DataBaseConnection($"Data Source={dBFile}");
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

        PopulateGlobalInformation();
    }

    private void PopulateGlobalInformation()
    {
        if (!Connected)
        {
            return;
        }

        MetaDataTypes = DataConnection.Reader.GetMetaDataTypes();

        // done; tell the system data is ready to be read
        EmitSignal(SignalName.PostConnectionGlobalDataReady);
    }
}
