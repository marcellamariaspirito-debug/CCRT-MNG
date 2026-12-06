using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

using CCRT_MNG.Helpers;

using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.RegularExpressions;
using CCRT_MNG.ViewModel;

namespace CCRT_MNG.ViewModel
{

    class CcrtCmpViewModel : ViewModelBase /*, INotifyDataErrorInfo*/
    {
        private readonly IService _service;
        //qui vanno le proprieta con i loro settaggi

        //per esempio ci andrà la stringa dentro la text per caricare il nome del file docx da caricare

        //poi una label che dica se è andato a buon fine il salvataggio finito il lavoro o dia degli errori 
        // (o una finestra che uno chiude?)

        //poi servendo solo un bottone che lancia il calcolo, non so se servono altre proprietà

        public CcrtCmpViewModel(IService service)
        {
            _service = service;
            /* ModelAppDU = new Model.ApplicationDataUsers();
             ModelAppDT = new Model.ApplicationDataTreatments();

             this.User = new User();
             //  this.Users = new ObservableCollection<User>();
             this.UsersName = new ObservableCollection<string>();
             CreateUserList();
             SaveIsEnabled = false;
             AddIsEnabled = true;
             DeleteIsEnabled = false;
             IsEnabled = true;
             IsEnabledPtcName = true;
             TaxCode = String.Empty;
             LastName = String.Empty;
             Name = String.Empty;
             //MARCY nn so se ci vanno tutti i campi




             //aggiunto per non vedere i campi rossi all'inizio
             _validationErrors.Clear();
             */
        }
    }
}