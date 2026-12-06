using System.ComponentModel;

namespace CCRT_MNG.ViewModel
{
    public class ViewModelBase : INotifyPropertyChanged
    {
        internal void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            { PropertyChanged(this, new PropertyChangedEventArgs(propertyName)); }
        }
        public event PropertyChangedEventHandler PropertyChanged;



    }


}