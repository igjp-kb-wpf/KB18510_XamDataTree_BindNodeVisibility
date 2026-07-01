using System.Collections.ObjectModel;
using System.ComponentModel;

namespace XamDataTree_BindNodeVisibility.Models
{
    class MainTreeViewModel : INotifyPropertyChanged
    {
        public MainTreeViewModel()
        {
            treeSource = new ObservableCollection<NodeData>();

            for (var i = 0; i < 10; i++)
            {
                var n = new NodeData
                {
                    ID = i,
                    Name = "Node" + i,
                    //三つおきにノードを非表示
                    IsVisible = i % 3 == 0 ? false : true,
                    Children = new ObservableCollection<NodeData>()
                };

                for (var j = 0; j < 5; j++)
                {
                    var n1 = new NodeData
                    {
                        ID = i + j,
                        Name = "Node" + i + " - " + j,
                        //二つおきにノードを非表示
                        IsVisible = j % 2 == 0 ? false : true,
                        Children = new ObservableCollection<NodeData>()
                    };

                    n.Children.Add(n1);

                    for (var k = 0; k < j + 1; k++)
                    {
                        var n2 = new NodeData
                        {
                            ID = i + j + k,
                            Name = "Node" + i + " - " + j + " - " + k,
                            //二つおきにノードを非表示
                            IsVisible = k % 2 == 1 ? false : true,
                        };
                        n1.Children.Add(n2);
                    }
                }

                treeSource.Add(n);
            }
        }

        private ObservableCollection<NodeData>? treeSource;

        public ObservableCollection<NodeData>? TreeSource
        {
            get { return treeSource; }
            set { treeSource = value; NotifyPropertyChanged("TreeSource"); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void NotifyPropertyChanged(String info)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(info));
            }
        }
    }
}
