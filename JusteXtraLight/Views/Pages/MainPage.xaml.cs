namespace JustExtraLight.Views.Pages;

public sealed partial class MainPage : Page
{
    bool animationInProgress;

    public MainPage()
    {
        InitializeComponent();
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        App.MWindow!.SetTitleBar(AppTitleBar);
        //Can't do this while targeting the current min windows version
        //AppVersionRun.Text = $"{AppInfo.Current.Package.Id.Version.Major}.{AppInfo.Current.Package.Id.Version.Minor}.{AppInfo.Current.Package.Id.Version.Build}";
        AppVersionRun.Text = $"{Package.Current.Id.Version.Major}.{Package.Current.Id.Version.Minor}.{Package.Current.Id.Version.Build}";
        await CreateFolder();
    }

    private async Task CreateFolder()
    {
        StorageFolder temporaryFolder = Microsoft.Windows.Storage.ApplicationData.GetDefault().TemporaryFolder;
        IReadOnlyList<StorageFolder> folders = await temporaryFolder.GetFoldersAsync();
        StorageFolder currentInstancetempFolder = await temporaryFolder.CreateFolderAsync($"TempFolder{folders.Count}", CreationCollisionOption.GenerateUniqueName);

        viewModel.TempFolder = currentInstancetempFolder;
    }

    private void ImageItemsView_DragOver(object sender, DragEventArgs e)
    {
        if (animationInProgress == false)
        {
            FilesOverAnimation.Begin();
            animationInProgress = true;
        }
        e.AcceptedOperation = DataPackageOperation.Copy;
    }

    private async void ImageItemsView_Drop(object sender, DragEventArgs e)
    {
        if (animationInProgress == true)
        {
            FilesOutAnimation.Begin();
            animationInProgress = false;
        }

        await viewModel.DropImages(e);
    }

    private void ImageItemsView_DragLeave(object sender, DragEventArgs e)
    {
        if (animationInProgress == true)
        {
            FilesOutAnimation.Begin();
            animationInProgress = false;
        }
    }
}