using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace DQMJoker3Pro
{
	internal class General : INotifyPropertyChanged
	{
		public event PropertyChangedEventHandler? PropertyChanged;

		public uint Money
		{
			get { return SaveData.Instance().ReadNumber(0x1C8, 4); }
			set { Util.WriteNumber(0x1C8, 4, value, 0, 999999); }
		}

		public uint Bank
		{
			get { return SaveData.Instance().ReadNumber(0x1CC, 4); }
			set { Util.WriteNumber(0x1CC, 4, value, 0, 99999999); }
		}

		public String Name
		{
			get { return SaveData.Instance().ReadText(0xFC, 14); }
			set { SaveData.Instance().WriteText(0xFC, 14, value); }
		}

		public uint Version
		{
			get { return SaveData.Instance().ReadNumber(0x37BE0, 1); }
			set { SaveData.Instance().WriteNumber(0x37BE0, 1, value); }
		}

		public void Refresh()
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(String.Empty));
		}
	}
}
