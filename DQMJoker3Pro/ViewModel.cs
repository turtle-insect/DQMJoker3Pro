using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace DQMJoker3Pro
{
	internal class ViewModel
	{
		// Menu
		public ICommand OpenFileCommand { get; init; }
		public ICommand ForceOpenFileCommand { get; init; }
		public ICommand SaveFileCommand { get; init; }
		public ICommand ImportFileCommand { get; init; }
		public ICommand ExportFileCommand { get; init; }
		// Choice
		public ICommand ChoiceMonsterTypeCommand { get; init; }
		public ICommand ChoiceMonsterPropertyCommand { get; init; }
		public ICommand ChoiceMonsterSkillCommand { get; init; }
		// Other
		public ICommand CopyMonsterCommand { get; init; }

		public General General { get; init; } = new General();
		public ObservableCollection<Monster> Monsters { get; private set; } = new ObservableCollection<Monster>();

		public int SelectMonsterIndex { get; set; } = -1;
		private uint maxMonsterIndex = 0;
		
		private Info mInfo = Info.Instance();

		public ViewModel()
		{
			OpenFileCommand = new RelayCommand(OpenFile, _ => true);
			ForceOpenFileCommand = new RelayCommand(ForceOpenFile, _ => true);
			SaveFileCommand = new RelayCommand(SaveFile, _ => true);
			ImportFileCommand = new RelayCommand(ImportFile, _ => true);
			ExportFileCommand = new RelayCommand(ExportFile, _ => true);
			ChoiceMonsterTypeCommand = new RelayCommand(ChoiceMonsterType, _ => true);
			ChoiceMonsterPropertyCommand = new RelayCommand(ChoiceMonsterProperty, _ => true);
			ChoiceMonsterSkillCommand = new RelayCommand(ChoiceMonsterSkill, _ => true);
			CopyMonsterCommand = new RelayCommand(CopyMonster, _ => true);
		}

		public void LoadFile(String filename)
		{
			FileOpen(filename, false);
		}

		private void Initialize()
		{
			General.Refresh();

			Monsters.Clear();
			SelectMonsterIndex = -1;
			maxMonsterIndex = 0;
			for (uint index = 0; index < 500; index++)
			{
				Monster monster = new Monster(0x3E8 + index * 240);
				if (monster.Type.Value == 0) continue;

				if (maxMonsterIndex < monster.Index) maxMonsterIndex = monster.Index;
				Monsters.Add(monster);
			}
		}

		private void OpenFile(Object? parameter)
		{
			var dlg = new OpenFileDialog();
			if (dlg.ShowDialog() == false) return;
			FileOpen(dlg.FileName, false);
		}

		private void ForceOpenFile(Object? parameter)
		{
			var dlg = new OpenFileDialog();
			if (dlg.ShowDialog() == false) return;
			FileOpen(dlg.FileName, true);
		}

		private void SaveFile(Object? parameter)
		{
			SaveData.Instance().Save();
		}

		private void ImportFile(Object? parameter)
		{
			var dlg = new OpenFileDialog();
			if (dlg.ShowDialog() == false) return;

			SaveData.Instance().Import(dlg.FileName);
			Initialize();
		}

		private void ExportFile(Object? parameter)
		{
			var dlg = new SaveFileDialog();
			if (dlg.ShowDialog() == false) return;

			SaveData.Instance().Export(dlg.FileName);
		}

		private void FileOpen(String filename, bool force)
		{
			if (SaveData.Instance().Open(filename, force) == false)
			{
				MessageBox.Show("CheckSum Error", "File Open", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}

			Initialize();
		}

		private void ChoiceMonsterType(Object? parameter)
		{
			var number = parameter as Number;
			if (number == null) return;

			number.Value = ChoiceID(ChoiceWindow.eType.eType, number.Value);
		}

		private void ChoiceMonsterProperty(Object? parameter)
		{
			var number = parameter as Number;
			if (number == null) return;

			number.Value = ChoiceID(ChoiceWindow.eType.eProperty, number.Value);
		}

		private void ChoiceMonsterSkill(Object? parameter)
		{
			var skill = parameter as Skill;
			if (skill == null) return;

			skill.ID = ChoiceID(ChoiceWindow.eType.eSkill, skill.ID);
		}

		private uint ChoiceID(ChoiceWindow.eType type, uint id)
		{
			var dlg = new ChoiceWindow();
			dlg.ID = id;
			dlg.Type = type;
			dlg.ShowDialog();
			return dlg.ID;
		}

		private void CopyMonster(Object? parameter)
		{
			if (SelectMonsterIndex < 0) return;
			if (SelectMonsterIndex >= Monsters.Count) return;
			if (Monsters.Count >= 500) return;

			uint address = 0x3E8 + (uint)Monsters.Count * 240;
			SaveData.Instance().Copy(0x3E8 + (uint)SelectMonsterIndex * 240, address, 240);
			Monster monster = new Monster(address);
			monster.Index = ++maxMonsterIndex;
			Monsters.Add(monster);

			// Total Count
			SaveData.Instance().WriteNumber(0x3BC, 4, (uint)Monsters.Count);
		}
	}
}
