using System;
using System.ComponentModel;

namespace Tronzelas.Client.ViewModel.Base;

public abstract class PropertyChanges() : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    public virtual void RaisePropertyChanged(string PropertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(PropertyName));
    }
}
