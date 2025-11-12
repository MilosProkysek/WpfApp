using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WPFLocalizeExtension.Engine;



namespace WpfApp;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private bool isEnglish = true;

    public MainWindow()
    {
        LocalizeDictionary.Instance.SetCurrentThreadCulture = true;
        LocalizeDictionary.Instance.IncludeInvariantCulture = false;
        InitializeComponent();
    }

    private void Button_Click(object sender, RoutedEventArgs e)
    {
        //Language switch
        if(isEnglish)
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");
        }
        else
        {
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("cs-CZ");
        }
        isEnglish = !isEnglish;
        LocalizeDictionary.Instance.Culture = Thread.CurrentThread.CurrentUICulture;

        //this.lbTest.Content = global::WpfApp.Lang.MyContent;
    }
}