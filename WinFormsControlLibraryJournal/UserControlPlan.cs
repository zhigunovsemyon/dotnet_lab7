namespace WinFormsControlLibraryJournal;

public partial class UserControlPlan : UserControl
{
	private readonly Electives.Journal _journal = Electives.Journal.Get;
	public UserControlPlan () => this.InitializeComponent();
}
