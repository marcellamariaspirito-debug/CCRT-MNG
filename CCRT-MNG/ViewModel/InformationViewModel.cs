
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;


namespace CCRT_MNG.ViewModel
{
    class InformationViewModel : ViewModelBase
    {


        public InformationViewModel()
        {


            try
            {
                //// get deployment version
                Version = Assembly.GetExecutingAssembly().GetName().Version.ToString();

                if (Version == null)
                {
                    throw new Exception("NULL Version");
                }
            }
            catch (Exception e)
            {
                //// you cannot read publish version when app isn't installed 
                //// (e.g. during debug)
                Version = "not setted";
            }

            PCCode = GetUUID();

        }

        private string _Version;
        public string Version
        {
            get { return _Version; }
            set
            {
                _Version = value;
                OnPropertyChanged("Version");
            }
        }

        private string _PCCode;
        public string PCCode
        {
            get { return _PCCode; }
            set
            {
                _PCCode = value;
                OnPropertyChanged("PCCode");
            }
        }

        public string GetUUID()
        {
            var procStartInfo = new ProcessStartInfo("cmd", "/c " + "wmic csproduct get UUID")
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            var proc = new Process() { StartInfo = procStartInfo };
            proc.Start();

            return proc.StandardOutput.ReadToEnd().Replace("UUID", string.Empty).Trim().ToUpper();
        }
    }
}
