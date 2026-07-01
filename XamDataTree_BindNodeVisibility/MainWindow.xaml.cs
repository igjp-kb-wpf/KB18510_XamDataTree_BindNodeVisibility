using Infragistics.Controls.Menus;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using XamDataTree_BindNodeVisibility.Models;

namespace XamDataTree_BindNodeVisibility
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = new MainTreeViewModel();
        }
    }

    public class HideLastNodeLineConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var node = value as XamDataTreeNode;

            if (node != null && node.Manager.ParentNode != null)
            {
                var parent = node.Manager.ParentNode;
                var thisIndex = parent.Nodes.IndexOf(node);
                var isLastVisible = true;
                for (var i = thisIndex + 1; i < parent.Nodes.Count; i++)
                {
                    var nextNode = parent.Nodes[i];
                    if ((nextNode.Data as NodeData)!.IsVisible)
                    {
                        isLastVisible = false;
                        break;
                    }
                }
                if (isLastVisible)
                {
                    return Visibility.Collapsed;
                }
            }
            return Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return new NotImplementedException();
        }
    }

    public class ShowLastNodeLineConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var node = value as XamDataTreeNode;

            if (node != null && node.Manager.ParentNode != null && !node.HasChildren)
            {
                var parent = node.Manager.ParentNode;
                var thisIndex = parent.Nodes.IndexOf(node);
                var isLastVisible = true;
                for (var i = thisIndex + 1; i < parent.Nodes.Count; i++)
                {
                    var nextNode = parent.Nodes[i];
                    if ((nextNode.Data as NodeData)!.IsVisible)
                    {
                        isLastVisible = false;
                        break;
                    }
                }
                if (isLastVisible)
                {
                    return Visibility.Visible;
                }
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return new NotImplementedException();
        }
    }
}