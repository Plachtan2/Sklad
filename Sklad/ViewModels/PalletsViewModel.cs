using DataEntity;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sklad.ViewModels
{
    public class PalletsViewModel
    {

        public ObservableCollection<PalletType> PalletTypeValues { get; } =
            new(Enum.GetValues<PalletType>());

        public ObservableCollection<PalletStatus> PalletStatusValues { get; } =
            new(Enum.GetValues<PalletStatus>());



    }
}
