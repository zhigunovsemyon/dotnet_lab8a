namespace dotnet_lab8a
{
	public partial class FormMain : Form
	{
		public FormMain ()
		{
			InitializeComponent();
		}

		private void button1_Click (object sender, EventArgs e)
		{
			this.openFileDialog.ShowDialog();
		}
	}
}
