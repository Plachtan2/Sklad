using DataEntity;
using PropertyChanged;
using Sklad.Helpers;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Sklad.ViewModels
{
    [AddINotifyPropertyChangedInterface]
    public class PalletsViewModel
    {
        public ObservableCollection<Pallet> PalletsCol { get; set; }

        public Pallet? SelectedPallet { get; set; }

        private void OnSelectedPalletChanged()
        {
            CommandManager.InvalidateRequerySuggested();
        }

        public ObservableCollection<Material> MaterialsCol { get; set; }

        public ObservableCollection<PalletType> PalletTypeValues { get; } =
            new(Enum.GetValues<PalletType>());

        public ObservableCollection<PalletStatus> PalletStatusValues { get; } =
            new(Enum.GetValues<PalletStatus>());

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand SaveCommand { get; }

        public PalletsViewModel()
        {
            PalletsCol = new ObservableCollection<Pallet>(Globals.Context.Pallets);
            MaterialsCol = new ObservableCollection<Material>(Globals.Context.Materials);
            SelectedPallet = null;

            AddCommand = new RelayCommand(ExecuteAdd);
            DeleteCommand = new RelayCommand(ExecuteDelete, CanExecuteDelete);
            SaveCommand = new RelayCommand(ExecuteSave, CanExecuteSave);
        }

        private void ExecuteAdd(object? parameter)
        {
            var newPallet = new Pallet
            {
                Type = PalletType.Small,
                Status = PalletStatus.Stored,
                Quantity = 0,
                Material = null
            };

            Globals.Context.Pallets.Add(newPallet);
            PalletsCol.Add(newPallet);
            SelectedPallet = newPallet;
        }

        private bool CanExecuteDelete(object? parameter) => SelectedPallet != null;

        private void ExecuteDelete(object? parameter)
        {
            if (SelectedPallet == null)
                return;

            string palletLabel = SelectedPallet.PalletId > 0
                ? $"ID {SelectedPallet.PalletId}"
                : "novou neuloženou paletu";

            var result = MessageBox.Show(
                $"Opravdu chcete smazat paletu ({palletLabel})?",
                "Potvrzení",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Globals.Context.Pallets.Remove(SelectedPallet);
                PalletsCol.Remove(SelectedPallet);
                SelectedPallet = null;
            }
        }

        private bool CanExecuteSave(object? parameter) =>
            PalletsCol.All(p => p.IsValid);

        private void ExecuteSave(object? parameter)
        {
            if (parameter is DataGrid grid)
            {
                bool cellCommitted = grid.CommitEdit(DataGridEditingUnit.Cell, exitEditingMode: true);
                bool rowCommitted = grid.CommitEdit(DataGridEditingUnit.Row, exitEditingMode: true);

                if (!cellCommitted || !rowCommitted || HasVisualValidationErrors(grid))
                {
                    MessageBox.Show(
                        "Formulář obsahuje neplatné údaje. Opravte prosím chyby označené v tabulce.",
                        "Chyba ověření",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }
            }

            if (PalletsCol.Any(p => !p.IsValid))
            {
                MessageBox.Show(
                    "Formulář obsahuje neplatné údaje. Opravte prosím chyby označené v tabulce.",
                    "Chyba ověření",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            Globals.TrySaveData();
        }

        private static bool HasVisualValidationErrors(DependencyObject parent)
        {
            if (Validation.GetHasError(parent))
                return true;

            int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < childrenCount; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (HasVisualValidationErrors(child))
                    return true;
            }

            return false;
        }
    }
}