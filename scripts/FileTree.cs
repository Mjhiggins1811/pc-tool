using System.Collections.Generic;
using Godot;
using PC.Utils;

public partial class FileTree : Control
{

	Tree _tree;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_tree = GetNode<Tree>("%Tree");

		GlobalResources.Instance.ConnectionEstablished += PopulateTree;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void PopulateTree()
	{
		// make sure the connect was established
		if (!GlobalResources.Instance.Connected)
		{
			return;
		}

		// clear the tree
		_tree.Clear();
		_tree.CreateItem().SetText(0, "root");

		// get all the root folders
		Dictionary<int, string> rootFolders = GlobalResources.Instance.DataConnection.GetRootFoldersIdName();

		// make tree items out of them
		foreach(int folderId in rootFolders.Keys)
		{
			TreeItem newItem = _tree.CreateItem();
			
			newItem.SetText(0, rootFolders[folderId]);
		}

	}
}
