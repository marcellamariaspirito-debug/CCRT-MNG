using CCRT_MNG.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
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

using System.Collections.ObjectModel;



namespace CCRT_MNG.Views
{
    /// <summary>
    /// Logica di interazione per CcrtCmpUC.xaml
    /// </summary>
    public partial class CcrtCmpUC : UserControl
    {
        public CcrtCmpUC()
        {
            Helpers.Service Service = new Helpers.Service();
            InitializeComponent();
            CcrtCmpViewModel ccrtCmpViewModel = new CcrtCmpViewModel(Service);
            this.DataContext = ccrtCmpViewModel;
        }
    }
}
