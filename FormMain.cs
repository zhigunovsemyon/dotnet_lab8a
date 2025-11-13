namespace dotnet_lab8a;

/// <summary> Форма редактора </summary>
public partial class FormMain : Form
{
	/// <summary> Конструктор формы </summary>
	public FormMain () => this.InitializeComponent();

	/// <summary> Обработка нажатия на кнопку выбора файла  </summary>
	private void buttonSelectFile_Click (object sender, EventArgs e)
	{
		if (DialogResult.OK != this.openFileDialog.ShowDialog()) {
			return;
		}
		this.textBoxPath.Text = this.openFileDialog.FileName;
	}
}
