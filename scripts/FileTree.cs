using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using Godot;
using PC.Models;
using PC.Models.Interfaces;

public partial class FileTree : Control
{

	private Tree _tree;
	private Dictionary<TreeItem, int> _treeItemToFolderId = new Dictionary<TreeItem, int>();
	private Dictionary<TreeItem, int> _treeItemToFileId = new Dictionary<TreeItem, int>();
	private FolderSettings _folderSettings;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_tree = GetNode<Tree>("%Tree");
		_folderSettings = GetNode<FolderSettings>("%FolderSettings");

		GlobalResources.Instance.ConnectionEstablished += PopulateTree;
		_tree.ItemSelected += SelectItem;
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
		Dictionary<int, string> rootFolders = GlobalResources.Instance.DataConnection.Reader.GetRootFoldersIdName();

		// make tree items out of them
		foreach(int folderId in rootFolders.Keys)
		{
			TreeItem newItem = _tree.CreateItem();
			newItem.SetText(0, rootFolders[folderId]);
			_treeItemToFolderId[newItem] = folderId;

			// this need to then recurse through the tree and add folders per child - needs
			// to interact with the view
			
			CreateTreeWithFolderAndFiles(folderId, newItem);
			
		}

	}

	private void CreateTreeWithFolderAndFiles(int folderId, TreeItem parentItem)
	{
		// get the folder (this will already exist in the tree)
		Folder folder = (Folder)GlobalResources.Instance.DataConnection.Reader.GetFolderById(folderId);

		// for each child folder, create a new tree item and recurse
		foreach(FolderTemplate<IFolder> childFolderTemplate in folder.Folders)
		{
			TreeItem newItem = _tree.CreateItem(parentItem);
			newItem.SetText(0, childFolderTemplate.Name);
			_treeItemToFolderId[newItem] = childFolderTemplate.Id;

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
		_treeItemToFileId[newItem] = typedFile.Id;
	}

	private void SelectItem()
	{
		// get the item and what it represents
		TreeItem selectedItem = _tree.GetSelected();

		// check if it's a folder
		if (_treeItemToFolderId.ContainsKey(selectedItem))
		{
			// this is a folder so populate the folder controls
			_folderSettings.Populate(_treeItemToFolderId[selectedItem]);
		}
		else if (_treeItemToFileId.ContainsKey(selectedItem))
		{
			// this is file so populate the file controls
		}
	}
}