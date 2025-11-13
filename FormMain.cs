namespace dotnet_lab8a;

/// <summary> Форма редактора </summary>
public partial class FormMain : Form
{
	private readonly FileSystemWatcher _watcher = new();

	/// <summary> Конструктор формы </summary>
	public FormMain ()
	{
		this.InitializeComponent();
		this._watcher.NotifyFilter = NotifyFilters.LastWrite
			| NotifyFilters.Security
			| NotifyFilters.Attributes;

		this._watcher.Changed += Load_File;

		//todo: удаление файла
		this._watcher.Error += DropTextFile;
		this._watcher.Deleted += DropTextFile;
		this._watcher.Renamed += DropTextFile;
	}

	/// <summary> Обработка нажатия на кнопку выбора файла  </summary>
	private void buttonSelectFile_Click (object sender, EventArgs e)
	{
		if (DialogResult.OK != this.openFileDialog.ShowDialog()) {
			return;
		}

		this.DropTextFile(null, EventArgs.Empty);
		this.textBoxPath.Text = this.openFileDialog.FileName;
		this._watcher.Path = Path.GetDirectoryName(this.openFileDialog.FileName) ?? "";
		this._watcher.Filter = Path.GetFileName(this.openFileDialog.FileName);
		this.Load_File(null, EventArgs.Empty);
	}

	/// <summary> Обработка по обновлению выводимого текста </summary>
	private void Load_File (object? sender, EventArgs e)
	{
		var filename = this.openFileDialog.FileName;
		Thread.Sleep(TimeSpan.FromSeconds(0.11));
		var tb = this.textBoxFile;
		tb.Invoke(() => { tb.Clear(); });

		try {
			using var file = File.OpenText(filename);
			tb.Invoke(() => {
				while (!file.EndOfStream) {
					tb.Text += file.ReadLine() + "\r\n";
				}
			});
			this._watcher.EnableRaisingEvents = true;
		}
		catch (System.Exception ex) {
			MessageBox.Show($"При чтении {filename} возникла ошибка: \r\n{ex.Message}");
		}
	}

	/// <summary> Сброс полей и наблюдателя </summary>
	private void DropTextFile (object? sender, EventArgs e)
	{
		this._watcher.EnableRaisingEvents = false;
		this.textBoxFile.Clear();
		this.textBoxPath.Clear();
	}

	/// <summary> Запись в файл </summary>
	private void buttonSave_Click (object sender, EventArgs e)
	{
		var filename = this.openFileDialog.FileName;
		var tb = this.textBoxFile;
		if (tb.Text == "") {
			MessageBox.Show("Не выбран открытый файл!");
			return;
		}

		try {
			File.WriteAllLines(filename, tb.Lines);
		}
		catch (System.Exception ex) {
			MessageBox.Show($"При записи {filename} возникла ошибка: \r\n{ex.Message}");
		}
	}
}
