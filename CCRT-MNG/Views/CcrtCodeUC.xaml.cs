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

namespace CCRT_MNG.Views
{
    /// <summary>
    /// Logica di interazione per CcrtSum.xaml
    /// </summary>
    public partial class CcrtCodeUC : UserControl
    {
        public CcrtCodeUC()
        {
            Helpers.Service Service = new Helpers.Service();
            InitializeComponent();
            CcrtCodeViewModel ccrtCodeViewModel = new CcrtCodeViewModel(Service);
            this.DataContext = ccrtCodeViewModel;
        }

       
    }
}
