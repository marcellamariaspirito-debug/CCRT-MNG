using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Diagnostics;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using CCRT_MNG.Helpers;

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.RegularExpressions;
using CCRT_MNG.ViewModel;
using System.IO;

namespace CCRT_MNG.ViewModel
{
    // INotifyDataErrorInfo
    class CcrtCodeViewModel : ViewModelBase 
    {
       private readonly IService _service;
              
       public CcrtCodeViewModel(IService service)
       {
            _service = service;
          
        }
      
    }
}