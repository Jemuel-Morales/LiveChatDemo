using System.Collections.Specialized;
using System.Windows;
using System.Windows.Input;
using LiveChat.Client.WPF.ViewModels;

namespace LiveChat.Client.WPF;
/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow(MainWindowViewModel vm)
    {
        InitializeComponent();

        DataContext = vm;

        vm.Messages.CollectionChanged += Messages_CollectionChanged;
    }

    private void Messages_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        //if (MessagesListBox.Items.Count > 0)
        //{
        //    MessagesListBox.ScrollIntoView(MessagesListBox.Items.CurrentItem);
        //}
        if (e.Action != NotifyCollectionChangedAction.Add)
            return;

        Dispatcher.BeginInvoke(() =>
        {
            MessagesListBox.ScrollIntoView(e.NewItems![0]);
        }, System.Windows.Threading.DispatcherPriority.Loaded);
    }

    private void MessageTextBox_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
            return;

        if (DataContext is MainWindowViewModel vm && vm.SendCommand.CanExecute(null))
        {
            vm.SendCommand.Execute(null);

            e.Handled = true;
        }
    }
}