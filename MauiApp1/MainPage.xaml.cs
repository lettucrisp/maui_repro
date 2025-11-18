using System.Windows.Input;

namespace MauiApp1;

public partial class MainPage : ContentPage
{
	int count = 0;

	public MainPage()
	{
		InitializeComponent();
        BindingContext = this;
	}

    public ICommand TapCommand => new Command(() =>
    {
		count++;

		if (count == 1)
			CounterLabel.Text = $"Clicked {count} time";
		else
			CounterLabel.Text = $"Clicked {count} times";
    });

    public ICommand PointerEnteredCommand => new Command(() =>
    {
        BorderWithPointer.BackgroundColor = Colors.LightGreen;
    });

    public ICommand PointerExitedCommand => new Command(() =>
    {
        BorderWithPointer.BackgroundColor = Colors.Gray;
    });
}
