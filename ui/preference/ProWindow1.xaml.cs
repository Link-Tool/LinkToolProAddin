using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using LinkToolAddin.host.llm;
using LinkToolAddin.host.llm.entity;
using Newtonsoft.Json;
using Path = System.IO.Path;

namespace LinkToolAddin.ui.preference
{
    /// <summary>
    /// Interaction logic for ProWindow1.xaml
    /// </summary>
    public partial class ProWindow1 : ArcGIS.Desktop.Framework.Controls.ProWindow
    {
        private bool firstInitialize = true;

        private string currentModelPlatform = "阿里通义百炼";

        private List<string> curAvailableModels = new List<string>();

        private string llmConfigPath = "";

        private Dictionary<string, Dictionary<string, object>> llmConfigDictionary =
            new Dictionary<string, Dictionary<string, object>>();
        public ProWindow1()
        {
            InitializeComponent();
            string runPath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            string runDir = Path.GetDirectoryName(Path.GetDirectoryName(Path.GetDirectoryName(runPath)));
            string configDir = Path.Join(runDir, "linktool");
            if (!Directory.Exists(configDir))
            {
                Directory.CreateDirectory(configDir);
            }
            llmConfigPath = Path.Join(configDir, "llm-config.json");
            llmConfigDictionary.Add("阿里通义百炼",new Dictionary<string, object>{{"apiKey",""},{"model",new List<string>()}});
            llmConfigDictionary.Add("DMXAPI",new Dictionary<string, object>{{"apiKey",""},{"model",new List<string>()}});
            llmConfigDictionary.Add("硅基流动",new Dictionary<string, object>{{"apiKey",""},{"model",new List<string>()}});
            if (!File.Exists(llmConfigPath))
            {
                File.WriteAllText(llmConfigPath, JsonConvert.SerializeObject(llmConfigDictionary));
            }
            else
            {
                string oldLlmConfigJson = File.ReadAllText(llmConfigPath);
                llmConfigDictionary = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, object>>>(oldLlmConfigJson);
            }

            SubSettingListView_OnSelected(null,null);
        }

        private void SubSettingListView_OnSelected(object sender, RoutedEventArgs e)
        {
            SettingListViewItem item = SubSettingListView.SelectedItem as SettingListViewItem;
            if (firstInitialize || item == null)
            {
                firstInitialize = false;
                return;
            }
            SettingListViewItem mainSettingListViewItem = MainSettingListView.SelectedItem as SettingListViewItem;
            if (mainSettingListViewItem != null && mainSettingListViewItem.Id == 1 && item != null)
            {
                currentModelPlatform = item.Name;
                if (item.Name == "阿里通义百炼")
                {
                    var modelApiGrid = (Grid)FindName("ModelApiGrid");
                    modelApiGrid.Visibility = Visibility.Visible;
                }else if (item.Name == "DMXAPI")
                {
                    var modelApiGrid = (Grid)FindName("ModelApiGrid");
                    modelApiGrid.Visibility = Visibility.Visible;
                }
                else if (item.Name == "硅基流动")
                {
                    var modelApiGrid = (Grid)FindName("ModelApiGrid");
                    modelApiGrid.Visibility = Visibility.Visible;
                }
                Dictionary<string, object> config = llmConfigDictionary[currentModelPlatform];
                ApiKeyTextBox.Text = llmConfigDictionary[currentModelPlatform]["apiKey"].ToString();
                if (llmConfigDictionary[currentModelPlatform]["model"] != null)
                {
                    List<string> modelList = JsonConvert.DeserializeObject<List<string>>(llmConfigDictionary[currentModelPlatform]["model"].ToString());
                    curAvailableModels.Clear();
                    if (modelList != null)
                    {
                        foreach (string model in modelList)
                        {
                            curAvailableModels.Add(model);
                        }
                    }
                }
            }
        }

        private async void ReadModelButton_OnClick(object sender, RoutedEventArgs e)
        {
            if (currentModelPlatform == "")
            {
                return;
            }else if (currentModelPlatform == "阿里通义百炼")
            { 
                Bailian bailian = new Bailian()
                {
                    api_key = ApiKeyTextBox.Text
                };
                ModelListResult availableModels = await bailian.GetAvailableModels();
                curAvailableModels.Clear();
                foreach (var item in availableModels.data)
                {
                    curAvailableModels.Add(item.id);
                    ModelListView.Items.Add(new ListViewItem()
                    {
                        Content = item.id
                    });
                }
            }else if (currentModelPlatform == "DMXAPI")
            { 
                DmxApi dmxApi = new DmxApi();
                dmxApi.api_key = ApiKeyTextBox.Text;
                DmxModelListResult availableModels = await dmxApi.GetAvailableModels();
                curAvailableModels.Clear();
                foreach (var item in availableModels.Data)
                {
                    curAvailableModels.Add(item.Id);
                    ModelListView.Items.Add(new ListViewItem()
                    {
                        Content = item.Id
                    });
                }
            }
        }

        private void SaveModelButton_OnClick(object sender, RoutedEventArgs e)
        {
            string newJson = "";
            using (StreamReader sr = new StreamReader(llmConfigPath))
            {
                string json = sr.ReadToEnd();
                Dictionary<string, Dictionary<string,object>> oldConfigDictionary = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string,object>>>(json);
                oldConfigDictionary[currentModelPlatform]["apiKey"] = ApiKeyTextBox.Text;
                oldConfigDictionary[currentModelPlatform]["model"] = curAvailableModels;
                newJson = JsonConvert.SerializeObject(oldConfigDictionary, Formatting.Indented);
            }
            File.WriteAllText(llmConfigPath, newJson);
        }
    }
}
