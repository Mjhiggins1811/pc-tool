using System;
using System.Collections.Generic;
using Godot;
using PC.Models;
using PC.Models.Interfaces;

public partial class FileTree : Control
{

	private Tree _tree;
	private Dictionary<int, TreeItem> _FolderIdToTreeItem = new Dictionary<int, TreeItem>();
	private Dictionary<int, TreeItem> _FileIdToTreeItem = new Dictionary<int, TreeItem>();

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
			_FolderIdToTreeItem[folderId] = newItem;

			// this need to then recurse through the tree and add folders per child - needs
			// to interact with the view
			
			CreateTreeWithFolderAndFiles(folderId, newItem);
			
		}

	}

	private void CreateTreeWithFolderAndFiles(int folderId, TreeItem parentItem)
	{
		// get the folder (this will already exist in the tree)
		Folder folder = (Folder)GlobalResources.Instance.DataConnection.GetFolderById(folderId);

		// for each child folder, create a new tree item and recurse
		foreach(FolderTemplate<IFolder> childFolderTemplate in folder.Folders)
		{
			TreeItem newItem = _tree.CreateItem(parentItem);
			newItem.SetText(0, childFolderTemplate.Name);
			_FolderIdToTreeItem[childFolderTemplate.Id] = newItem;

			// recurse
			CreateTreeWithFolderAndFiles(childFolderTemplate.Id, newItem);
		}

		// for each file in the folder, create a new tree item
		foreach(Object file in folder.Files.Resources)
		{
			MakeFileTreeItem(file, parentItem);
		}
	}

	private void MakeFileTreeItem<T>(T file, TreeItem parentItem)
	{
		// cast to the template so we can treat it like a file without having to specify the generic parameter of IFile 
		// (since we don't know) and we don't care about anything that relies on the generic here
		IFileTemplate typedFile = (IFileTemplate)file;
		TreeItem newItem = _tree.CreateItem(parentItem);
		newItem.SetText(0, typedFile.Name);
		_FileIdToTreeItem[typedFile.Id] = newItem;
	}
}