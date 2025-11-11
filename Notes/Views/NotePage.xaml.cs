namespace Notes.Views;

[QueryProperty(nameof(ItemId), nameof(ItemId))]

public partial class NotePage : ContentPage
{

	public string ItemId
	{
		set { LoadNote(value); }
    }

    public NotePage()
    {
        InitializeComponent();

        // Create a new blank note as default
        BindingContext = new Models.Notes
        {
            Filename = string.Empty,
            Date = DateTime.Now,
            Text = string.Empty
        };
    }

    //   public NotePage()
    //{
    //	InitializeComponent();

    //	string appDatePath = FileSystem.AppDataDirectory;
    //	string randomFileName = $"{Path.GetRandomFileName()}.notes.txt";
    //   }

    private void LoadNote(string filename)
	{
		Models.Notes noteModel = new Models.Notes();
		noteModel.Filename = filename;

		if (File.Exists(filename)) 
		{
			noteModel.Date = File.GetCreationTime(filename);
			noteModel.Text = File.ReadAllText(filename);
        }

		BindingContext = noteModel ;
    }


    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        if (BindingContext is Models.Notes note)
        {
            if (string.IsNullOrEmpty(note.Filename))
            {
                string appDataPath = FileSystem.AppDataDirectory;
                note.Filename = Path.Combine(appDataPath, $"{Path.GetRandomFileName()}.notes.txt");
            }

            note.Date = DateTime.Now;
            File.WriteAllText(note.Filename, TextEditor.Text);

            await DisplayAlert("Saved", $"Note saved to:\n{note.Filename}", "OK");

            await Task.Delay(200); // optional stability delay
            await Shell.Current.GoToAsync("..");
        }
        else
        {
            await DisplayAlert("Error", "BindingContext is null!", "OK");
        }
    }


    private async void DeleteButton_Clicked(object sender, EventArgs e)
	{
		if (BindingContext is Models.Notes note)
		{
			if (File.Exists(note.Filename))
				File.Delete(note.Filename);
		}
		await Shell.Current.GoToAsync("..");
    }
}