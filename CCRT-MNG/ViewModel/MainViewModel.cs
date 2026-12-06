using CCRT_MNG.Helpers;
using CCRT_MNG.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace CCRT_MNG.ViewModel
{
    public class MainViewModel : ViewModelBase
    {
        Helpers.Service Service = new Helpers.Service();
        public RelayCommand VisualizeInformation { get; set; }
        public RelayCommand CcrtSum { get; set; }
        public RelayCommand CcrtCmp { get; set; }
       

        private object loadedControl;
        public object LoadedControl
        {
            get { return loadedControl; }
            set
            {
                loadedControl = value;
                OnPropertyChanged("LoadedControl");
            }
        }


        public MainViewModel()
        {
            VisualizeInformation = new RelayCommand(DoVisualizeInformation, CanDoVisualizeInformation);
            CcrtSum = new RelayCommand(DoNewCcrtSum, CanDoNewCcrtSum);
            CcrtCmp = new RelayCommand(DoNewCcrtCmp, CanDoNewCcrtCmp);
        }

        private bool CanDoNewCcrtSum(object obj)
        {
            return true;
        }
        private void DoNewCcrtSum(object obj)
        {
            LoadedControl = new CcrtSumViewModel(Service);

        }

        private bool CanDoNewCcrtCmp(object obj)
        {
            return true;
        }
        private void DoNewCcrtCmp(object obj)
        {
            LoadedControl = new CcrtCmpViewModel(Service);

        }

        private bool CanDoVisualizeInformation(object obj)
        {
                return true;
        }

        private void DoVisualizeInformation(object obj)
        {
            LoadedControl = new InformationViewModel();

        }
    }
}


