using Godot;
using Microsoft.Data.Sqlite;

public partial class Home : Control
{

	private MenuButton _fileMenu;
	private FileDialog _fileDialog;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_fileMenu = GetNode<MenuButton>("%FileMenu");
		_fileDialog = GetNode<FileDialog>("%FileDialog");

		_fileMenu.GetPopup().IdPressed += OnFileBUttonPressed;
		_fileDialog.FileSelected += OnFileSelected;
	}

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
	{
	}

	private void OnFileBUttonPressed(long id)
	{
		if(id == 0)
		{
			_fileDialog.PopupFileDialog();	
		}
	}

	private void OnFileSelected(string path)
	{
		GlobalResources.Instance.StartDataConnection(path);
	}
}
