using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Vms.Desktop.Views
{
    public partial class PopoutWindow : Window
    {
        private LiveTileControl _originalTile;

        public PopoutWindow(LiveTileControl tile)
        {
            InitializeComponent();
            _originalTile = tile;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
