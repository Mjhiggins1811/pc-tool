using Godot;
using PC.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;

public partial class FolderSettings : Control
{

	OptionButton _userSelect;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_userSelect = GetNode<OptionButton>("%UserSecOptionButton");

		GlobalResources.Instance.ConnectionEstablished += PopulateUsers;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void Populate(int FolderId)
	{
		// get the folder to populate this with
		IFolder folder = GlobalResources.Instance.DataConnection.GetFolderById(FolderId);

		// name
		GetNode<LineEdit>("%NameLineEdit").Text = folder.Name;

		//security
		GetNode<CheckButton>("%HasSecCheckButton").ButtonPressed = folder.SecurityInfo.HasSecurity;
		GetNode<SpinBox>("%LevelSecSpinBox").Value = folder.SecurityInfo.SecurityLevel;
		
		// users
		_userSelect.Select(folder.SecurityInfo.UserId);

		// set the selected folder to the object so we have something to update.
		GlobalResources.Instance.SelectedFolder = folder;

		
	}

	private void PopulateUsers()
	{
		// get all the users in the system
		Dictionary<int, string> users = GlobalResources.Instance.DataConnection.GetUsers();

		// add the users to the user drop down in the sec tab
		
		foreach(KeyValuePair<int, string> user in users)
		{
			_userSelect.AddItem(user.Value, user.Key);
		}
	}
}