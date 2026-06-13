using AtArayanKelebeklerTools.Models.TranslationModel;

namespace AtArayanKelebeklerTools.ViewModels;

public class ThanksViewModel : BaseViewModel
{
    private ThanksTranslation _translation;

    public ThanksViewModel()
    {
        Translation = new ThanksTranslation();
    }

    public ThanksTranslation Translation
    {
        get => _translation;
        set
        {
            _translation = value;
            OnPropertyChanged();
        }
    }
}