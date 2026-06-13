using AtArayanKelebeklerTools.ViewModels;
using System;

namespace AtArayanKelebeklerTools.Models.NetworkModel;

public class PartyMemberCircle : BaseViewModel
{
    public Guid UserGuid { get; set; }

    private string _name;

    public string Name
    {
        get => _name;
        set
        {
            _name = value;
            OnPropertyChanged();
        }
    }
}