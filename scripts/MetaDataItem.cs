using Godot;
using System.Collections.Generic;
using System;

public partial class MetaDataItem : MarginContainer
{

	private OptionButton _addMetaDataTypeList;
	private LineEdit _valueEdit;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_addMetaDataTypeList = GetNode<OptionButton>("ItemHBox/TypeOption");
		_valueEdit = GetNode<LineEdit>("ItemHBox/ValueEdit");

		GlobalResources.Instance.PostConnectionGlobalDataReady += PopulateMetaDataTypes;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void Populate(int metaDataId, string value)
	{
		PopulateMetaDataTypes();

		_addMetaDataTypeList.Select(_addMetaDataTypeList.GetItemIndex(metaDataId));
		_valueEdit.Text = value;
	}

	private void PopulateMetaDataTypes()
	{
		// clear anything that's already there
		_addMetaDataTypeList.Clear();

		// add everything from the global type list
		foreach(KeyValuePair<int, string> type in GlobalResources.Instance.MetaDataTypes)
		{
			_addMetaDataTypeList.AddItem(type.Value, type.Key);
		}
	}
}
