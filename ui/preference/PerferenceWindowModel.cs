using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Xaml.Behaviors.Core;

namespace LinkToolAddin.ui.preference;

public class PerferenceWindowModel
{
    public ObservableCollection<SettingListViewItem> MainSettingListViewItems { get; set; }
    public SettingListViewItem MainSettingSelectedItem { get; set; }
    
    public ICommand MainSettingItemSelectedCommand { get; set; }
    
    public ObservableCollection<SettingListViewItem> SubSettingListViewItems { get; set; }
    public SettingListViewItem SubSettingSelectedItem { get; set; }
    
    public PerferenceWindowModel()
    {
        SettingListViewItem modelProvider = new SettingListViewItem { Id = 1, Name = "模型供应商" };
        MainSettingListViewItems = new ObservableCollection<SettingListViewItem>
        {
            modelProvider,
            new SettingListViewItem { Id = 2, Name = "MCP服务器" },
            new SettingListViewItem { Id = 3, Name = "知识库" }
        };
        SubSettingListViewItems = new ObservableCollection<SettingListViewItem>();
        MainSettingSelectedItem = modelProvider;
        MainSettingItemSelectedCommand = new ActionCommand(OnMainSettingSelected);
        SettingListViewItem tongYi = new SettingListViewItem { Id = 1, Name = "阿里通义百炼" };
        SubSettingListViewItems.Add(tongYi);
        SubSettingSelectedItem = tongYi;
        SubSettingListViewItems.Add(new SettingListViewItem { Id = 2, Name = "DMXAPI" });
        SubSettingListViewItems.Add(new SettingListViewItem { Id = 3, Name = "硅基流动" });
    }

    public void OnMainSettingSelected()
    {
        if (MainSettingSelectedItem == null)
        {
            return;
        }

        if (MainSettingSelectedItem.Id == 1)
        {
            //选择模型提供商
            SubSettingListViewItems.Clear();
            SubSettingListViewItems.Add(new SettingListViewItem { Id = 1, Name = "阿里通义百炼" });
            SubSettingListViewItems.Add(new SettingListViewItem { Id = 2, Name = "DMXAPI" });
            SubSettingListViewItems.Add(new SettingListViewItem { Id = 3, Name = "硅基流动" });
        }else if (MainSettingSelectedItem.Id == 2)
        { 
            SubSettingListViewItems.Clear();
        }else if (MainSettingSelectedItem.Id == 3)
        {
            SubSettingListViewItems.Clear();
        }
    }
}

public class SettingListViewItem
{
    public int Id { get; set; }
    public string Name { get; set; }
}