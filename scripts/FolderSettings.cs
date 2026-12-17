using Godot;
using PC.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;

public partial class FolderSettings : Control
{

	private OptionButton _userSelect;
	private OptionButton _addMetaDataTypeList;
	private VBoxContainer _metaListVBox;
	private PackedScene _meteListItemScene;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_userSelect = GetNode<OptionButton>("%UserSecOptionButton");
		_addMetaDataTypeList = GetNode<OptionButton>("%AddDataTypeList");
		_metaListVBox = GetNode<VBoxContainer>("%MetaListVBox");

		_meteListItemScene = GD.Load<PackedScene>("res://scenes/meta_data_item.tscn");

		GlobalResources.Instance.ConnectionEstablished += PopulateUsers;
		GlobalResources.Instance.PostConnectionGlobalDataReady += PopulateMetaDataTypes;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void Populate(int FolderId)
	{
		// get the folder to populate this with
		IFolder folder = GlobalResources.Instance.DataConnection.Reader.GetFolderById(FolderId);

		// name
		GetNode<LineEdit>("%NameLineEdit").Text = folder.Name;

		//security
		GetNode<CheckButton>("%HasSecCheckButton").ButtonPressed = folder.SecurityInfo.HasSecurity;
		GetNode<SpinBox>("%LevelSecSpinBox").Value = folder.SecurityInfo.SecurityLevel;
		
		// users
		_userSelect.Select(_userSelect.GetItemIndex(folder.SecurityInfo.UserId));

		// set the selected folder to the object so we have something to update.
		GlobalResources.Instance.SelectedFolder = folder;

		// meta data
		PopulateMetaData(folder);

	}

	private void PopulateUsers()
	{
		// clear the user select of previous items
		_userSelect.Clear();

		// get all the users in the system
		Dictionary<int, string> users = GlobalResources.Instance.DataConnection.Reader.GetUsers();

		// add the users to the user drop down in the sec tab
		
		foreach(KeyValuePair<int, string> user in users)
		{
			_userSelect.AddItem(user.Value, user.Key);
		}
	}

	private void PopulateMetaDataTypes()
	{
		// clear anything that's already there
		_addMetaDataTypeList.Clear();

		// add an 'selection prompt' option
		_addMetaDataTypeList.AddItem("Select Data Type...", 0);

		// add everything from the global type list
		foreach(KeyValuePair<int, string> type in GlobalResources.Instance.MetaDataTypes)
		{
			_addMetaDataTypeList.AddItem(type.Value, type.Key);
		}
	}

	private void PopulateMetaData(IFolder folder)
	{
		// clear anything that's already there
		foreach(Node node in _metaListVBox.GetChildren())
		{
			node.QueueFree();
		}

		// create an item for each one and populate it
		foreach(IMetaData entry in folder.MetaData)
		{
			MetaDataItem newItem = (MetaDataItem)_meteListItemScene.Instantiate();
			_metaListVBox.AddChild(newItem);

			newItem.Populate(entry.Id, entry.Value);
		}
	}
}