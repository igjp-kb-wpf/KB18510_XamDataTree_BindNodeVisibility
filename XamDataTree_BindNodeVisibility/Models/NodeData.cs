using System.Collections.ObjectModel;
using System.ComponentModel;

namespace XamDataTree_BindNodeVisibility.Models
{
    class NodeData : INotifyPropertyChanged
    {
        private int id;

        public int ID
        {
            get { return id; }
            set { id = value; NotifyPropertyChanged("ID"); }
        }

        private string? name;

        public string? Name
        {
            get { return name; }
            set { name = value; NotifyPropertyChanged("Name"); }
        }

        private bool isVisible;

        public bool IsVisible
        {
            get { return isVisible; }
            set { isVisible = value; NotifyPropertyChanged("IsVisible"); }
        }

        private ObservableCollection<NodeData>? children;

        public ObservableCollection<NodeData>? Children
        {
            get { return children; }
            set { children = value; NotifyPropertyChanged("Children"); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void NotifyPropertyChanged(String info)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(info));
            }
        }
    }
}
